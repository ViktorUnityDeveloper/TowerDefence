using System;
using UnityEngine;

namespace Original.Scripts.Application.Handlers
{
    public class GameResultHandler
    {
        public event Action OnWinEvent;
        
        public event Action OnLoseEvent;

        public void OnWin()
        {
            OnWinEvent?.Invoke();
            Debug.Log("GameEndHandler.OnWin");
        }

        public void OnLose()
        {
            OnLoseEvent?.Invoke();
            Debug.Log("GameEndHandler.OnLose");
        }
    }
}