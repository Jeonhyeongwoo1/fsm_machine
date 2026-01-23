using System;
using System.Collections.Generic;

public class MachineStateBehaviour<T>
{
    public T Owner { get; private set; }

    //Layer, State
    private Dictionary<int, List<StateData>> _machineStateDict = new();
    private Dictionary<int, IState<T>> _currentStateDict = new();
    private Dictionary<Type, IState<T>> _stateCacheDict = new Dictionary<Type, IState<T>>();
    
    private SortedSet<int> _layerSet = new SortedSet<int>();
    private Action<IState<T>> _onChangeStateAction;
    
    class StateData
    {
        public IState<T> FromState { get; private set; }
        public IState<T> ToState { get; private set; }
        public Func<bool> Action { get; private set; }
        public int Layer { get; private set; }
        public bool CanChangeState => Action.Invoke(); 
        
        public StateData(IState<T> fromState, IState<T> toState, Func<bool> action, int layer)
        {
            FromState = fromState;
            ToState = toState;
            Action = action;
            Layer = layer;
        }
    }
    
    public void Initialize(T owner, Action<IState<T>> onChangeStateAction)
    {
        Owner = owner;
        _onChangeStateAction = onChangeStateAction;
        
        Initialize();
    }

    public void Update()
    {
        foreach (int layer in _layerSet)
        {
            if (!_currentStateDict.TryGetValue(layer, out IState<T> currentState)
                || !_machineStateDict.TryGetValue(layer, out List<StateData> states))
            {
                continue;
            }
            
            bool hasTransition = false;
            foreach (StateData stateData in states)
            {
                //상태 전이
                if (stateData.CanChangeState && stateData.FromState == currentState)
                {
                    hasTransition = true;
                    ChangeState(stateData.FromState, stateData.ToState, layer);
                    break;
                }
            }

            if (!hasTransition)
            {
                currentState.Update();
            }
        }
    }

    public void ChangeState(IState<T> fromState, IState<T> toState, int layer)
    {
        fromState?.Exit();
        _currentStateDict[layer] = toState;
        toState.Enter();
        _onChangeStateAction?.Invoke(toState);
    }

    public void AddState<FromState, ToState>(Func<bool> action, int layer = 0)
        where FromState : IState<T>, new()
        where ToState : IState<T>, new()
    {
        if (!_layerSet.Contains(layer))
        {
            _layerSet.Add(layer);
        }

        var from = CreateOrGetState<FromState>();
        var to = CreateOrGetState<ToState>();
        from.Initialize(Owner);
        to.Initialize(Owner);
        
        StateData stateData = new StateData(from, to, action, layer);
        if (!_machineStateDict.ContainsKey(layer))
        {
            _machineStateDict.Add(layer, new List<StateData>());
        }
        _machineStateDict.TryGetValue(layer, out var list);

        if (!_currentStateDict.ContainsKey(layer))
        {
            _currentStateDict.Add(layer, from);
        }
        
        list ??= new List<StateData>();
        list.Add(stateData);
    }

    public void AddCompletionState()
    {
        foreach (int layer in _layerSet)
        {
            if (_currentStateDict.TryGetValue(layer, out IState<T> currentState))
            {
                currentState.Enter();
            }
        }
    }

    protected virtual void Initialize() { }
    protected virtual void AddStates() { }

    private IState<T> CreateOrGetState<TState>() where TState : IState<T>, new()
    {
        if (!_stateCacheDict.TryGetValue(typeof(TState), out var data))
        {
            _stateCacheDict[typeof(TState)] = data = new TState();
        }

        return data;
    }
}