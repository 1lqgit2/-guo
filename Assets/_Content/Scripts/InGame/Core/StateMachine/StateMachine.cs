using System;
using System.Collections;
using UnityEngine;

namespace _Content.InGame.Core
{
	public class StateMachine
	{
		public IState CurrentState { get; private set; }
        public virtual void SetCurrentState(IState state)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state));

            if (CurrentState != null && _currentPlayCoroutine != null) 
            {
                Skip();
            }
            
            CurrentState = state;
            CoroutineHandler.StartStaticCoroutine(Play());
        }

        Coroutine _currentPlayCoroutine;
        bool _playLock;
        
        private IEnumerator Play()
        {
            if (!_playLock)
            {
                _playLock = true;
                
                CurrentState.Enter();

                _currentPlayCoroutine = CoroutineHandler.StartStaticCoroutine(CurrentState.Execute());
                
                yield return _currentPlayCoroutine;
                
                _currentPlayCoroutine = null;
            }
        }

        /// <summary>
        /// Interrupts the execution of the current state and finalizes it.
        /// </summary>
        /// <exception cref="Exception"></exception>
        private void Skip()
        {
            if (CurrentState == null)
                throw new Exception($"{nameof(CurrentState)} is null!");
            
            if (_currentPlayCoroutine != null)
            {
                CoroutineHandler.StopCoroutine(ref _currentPlayCoroutine);
                //finalize current state
                CurrentState.Exit();
                _currentPlayCoroutine = null;
                _playLock = false;
            }
        }
        
        public virtual void Run(IState state)
        {
            SetCurrentState(state);
            Run();
        }
        
        Coroutine m_LoopCoroutine;
        /// <summary>
        /// Turns on the main loop of the StateMachine.
        /// This method does not resume previous state if called after Stop()
        /// and the client needs to set the state manually.
        /// </summary>
        public virtual void Run() 
        {
            if (m_LoopCoroutine != null) //already running
                return;
            
            m_LoopCoroutine = CoroutineHandler.StartStaticCoroutine(Loop());
        }

        /// <summary>
        /// Turns off the main loop of the StateMachine
        /// </summary>
        public void Stop()
        {
            if (m_LoopCoroutine == null) //already stopped
                return;
            
            if (CurrentState != null && _currentPlayCoroutine != null) 
            {
                //interrupt currently executing state
                Skip();
            }
            
            CoroutineHandler.StopCoroutine(ref m_LoopCoroutine);
            CurrentState = null;
        }

        /// <summary>
        /// The main update loop of the StateMachine.
        /// It checks the status of the current state and its link to provide state sequencing
        /// </summary>
        /// <returns></returns>
        protected virtual IEnumerator Loop()
        {
            while (true)
            {
                if (CurrentState != null && _currentPlayCoroutine == null) //current state is done playing
                {
                    if (CurrentState.ValidateLinks(out var nextState))
                    {
                        if (_playLock)
                        {
                            //finalize current state
                            CurrentState.Exit();
                            _playLock = false;
                        }
                        CurrentState.DisableLinks();
                        SetCurrentState(nextState);
                        CurrentState.EnableLinks(); 
                    }
                }

                yield return null;
            }
        }

        public bool IsRunning => m_LoopCoroutine != null;
	}
}