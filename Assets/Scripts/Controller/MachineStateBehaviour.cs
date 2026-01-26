using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Transition<T>
{
    public IState<T> FromState { get; private set; }
    public IState<T> ToState { get; private set; }
    public Func<bool> Condition { get; private set; } // 전이 조건

    public Transition(IState<T> fromState, IState<T> toState, Func<bool> condition)
    {
        FromState = fromState;
        ToState = toState;
        Condition = condition;
    }
}

public class MachineStateBehaviour<T>
{
    public T Owner { get; private set; }

    //Layer, State
    private Dictionary<Type, IState<T>> _stateCacheDict = new();
    private Dictionary<int, Dictionary<Type, StateNode>> _stateNodeDict = new();
    private Dictionary<int, StateNode> _currentStateNodeDict = new();
    
    private SortedSet<int> _layerSet = new SortedSet<int>();
    private Action<IState<T>> _onChangeStateAction;
    
    class StateNode
    {
        public IState<T> State { get; private set; }
        public int Layer { get; private set; }
        public List<Transition<T>> TransitionList { get; private set; }

        public StateNode(IState<T> state, int layer)
        {
            State = state;
            Layer = layer;
            TransitionList = new List<Transition<T>>();
        }

        public void AddTransition(Transition<T> transition)
        {
            TransitionList.Add(transition);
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
            if (_currentStateNodeDict.TryGetValue(layer, out StateNode stateNode))
            {
                bool hasTransition = false;
                foreach (Transition<T> transition in stateNode.TransitionList)
                {
                    if (transition.Condition())
                    {
                        Type toStateType = transition.ToState.GetType();
                        if (_stateNodeDict[layer].TryGetValue(toStateType, out StateNode nextNode))
                        {
                            hasTransition = true;
                            ChangeState(nextNode, layer);
                        }
                    }
                }

                if (!hasTransition)
                {
                    stateNode.State.Update();
                }
            }
        }
    }

    private void ChangeState(StateNode stateNode, int layer)
    {
        StateNode prevStatData = _currentStateNodeDict[layer];
        prevStatData?.State?.Exit();
        
        _currentStateNodeDict[layer] = stateNode;
        stateNode.State.Enter();
        
        _onChangeStateAction?.Invoke(stateNode.State);
    }

    public void AddState<TState>(int layer = 0) where TState : IState<T>, new()
    {
        _layerSet.Add(layer);

        var newState = CreateOrGetState<TState>();
        if (!_stateNodeDict.TryGetValue(layer, out var stateNodeDict))
        {
            _stateNodeDict.Add(layer, stateNodeDict = new Dictionary<Type, StateNode>());
        }

        stateNodeDict[typeof(TState)] = new StateNode(newState, layer);
    }
    
    public void AddTransition<FromState, ToState>(Func<bool> condition, int layer = 0)
        where FromState : IState<T>, new()
        where ToState : IState<T>, new()
    {
        var fromState = CreateOrGetState<FromState>();
        var toState = CreateOrGetState<ToState>();
        
        if (!_stateNodeDict.TryGetValue(layer, out var stateNodeDict))
        {
            return;
        }

        if (stateNodeDict.TryGetValue(typeof(FromState), out StateNode stateNode))
        {
            stateNode.AddTransition(new Transition<T>(fromState, toState, condition));
        }
    }
    
    public void SetStartState<TState>(int layer = 0) where TState : IState<T>
    {
        if (_stateNodeDict.TryGetValue(layer, out var layerDict) &&
            layerDict.TryGetValue(typeof(TState), out StateNode startNode))
        {
            _currentStateNodeDict[layer] = startNode;
            startNode.State.Enter();
        }
    }
    
    private IState<T> CreateOrGetState<TState>() where TState : IState<T>, new()
    {
        if (!_stateCacheDict.TryGetValue(typeof(TState), out IState<T> state))
        {
            var newState = Activator.CreateInstance<TState>();
            newState.Initialize(this, Owner);
            state = newState;
            
            Type type = typeof(TState);
            _stateCacheDict.Add(type, newState);
        }

        return state;
    }
    
    protected virtual void Initialize() { }
    protected virtual void AddStates() { }
}