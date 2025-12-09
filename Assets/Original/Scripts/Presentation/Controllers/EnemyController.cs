using System;
using System.Collections.Generic;
using Original.Scripts.Application.Handlers;
using Original.Scripts.Domain.Entity;
using Original.Scripts.Domain.Interfaces;
using Original.Scripts.Presentation.View;
using UnityEngine;

namespace Original.Scripts.Presentation.Controllers
{
    public class EnemyController : IEnemyController
    {
        private readonly List<Transform> _waypoints;
        
        private readonly EnemyView _view;
        private readonly Enemy _enemy;
        
        private readonly RewardKilledEnemyHandler _rewardHandler;
        private readonly CompletePathEnemyHandler _completePathHandler;
        
        private int _currentWaypointIndex = 0;

        public bool IsActive => _enemy.IsAlive;
        
        public event Action<IEnemyController> OnDiedEvent;

        public event Action<IPooledObject> OnReturnToPoolEvent;
        
        public EnemyController(List<Transform> waypoints, EnemyView view, Enemy enemy,
            RewardKilledEnemyHandler rewardHandler, CompletePathEnemyHandler completePathHandler)
        {
            _waypoints = waypoints;
            _view = view;
            _enemy = enemy;
            _rewardHandler = rewardHandler;
            _completePathHandler = completePathHandler;

            _view.OnDamageChanged += _enemy.TakeDamage;
            
            _enemy.OnDeathEvent += OnDeathEvent;
            _enemy.OnCompletePathEvent += OnCompletePathEvent;
        }



        public void Update()
        {
            if(_enemy.IsAlive)
            {
                MoveWaypoints();
            }
        }

        private void MoveWaypoints()
        {
            if (_currentWaypointIndex < _waypoints.Count)
            {
                Vector3 target = _waypoints[_currentWaypointIndex].position;
                Vector3 currentPos = _view.Position;

                Vector3 direction = (target - currentPos).normalized;
                Vector3 move = direction * _enemy.Speed * Time.deltaTime;

                if (move.magnitude >= (target - currentPos).magnitude)
                {
                    move = target - currentPos;
                    _currentWaypointIndex++;
                }

                _view.SetPosition(currentPos + move);
            }
            
            if (_currentWaypointIndex >= _waypoints.Count)
            {
                _enemy.CompletePath();
                _currentWaypointIndex = 0;
            }

        }
        
        public void Reset()
        {
            _view.SetPosition(_waypoints[0].position);
            _currentWaypointIndex = 0;
            
            _enemy.Reset();
            _view.SetActive(true);
        }

        public void OnDespawn()
        {
            _enemy.SetAlive(false);
            _view.SetActive(false);
            OnReturnToPoolEvent?.Invoke(this);
        }

        public void Dispose()
        {
            _view.OnDamageChanged -= _enemy.TakeDamage;
            
            _enemy.OnDeathEvent -= OnDeathEvent;
            _enemy.OnCompletePathEvent -= OnCompletePathEvent;
        }

        private void OnDeathEvent()
        {
            _view.OnEnemyDiedInvoke();
            OnDespawn();
            _rewardHandler.AddReward(_enemy);
            OnDiedEvent?.Invoke(this);
        }

        private void OnCompletePathEvent()
        {
            _view.OnEnemyDiedInvoke();
            OnDespawn();
            _completePathHandler.CompletePath(_enemy);
            Debug.Log("player damage" + _enemy.Damage);
            OnDiedEvent?.Invoke(this);
        }
        
        
    }
}