using System.Collections.Generic;
using Original.Scripts.Domain.Entity;
using Original.Scripts.Domain.Entity.Projectiles;
using Original.Scripts.Domain.Interfaces;
using Original.Scripts.Presentation.View;
using UnityEngine;

namespace Original.Scripts.Presentation.Controllers
    {
        public class TowerController : ITowerController
        {
            protected readonly StandardTower _tower;
            protected readonly TowerView _view;
            
            protected readonly IPoolObject<BaseProjectile> _projectilePool;
            
            private List<EnemyView> _enemies = new List<EnemyView>();
            
            private EnemyView _tempTarget;
            protected EnemyView _currentTarget;
            
            public TowerController(StandardTower tower, TowerView view, IPoolObject<BaseProjectile> projectilePool)
            {
                _tower = tower;
                _view = view;
                _projectilePool = projectilePool;

                _view.OnEnemyEnter += AddEnemy;
                _view.OnEnemyExit += RemoveEnemy;
            }
            
            public void Update()
            {
                if (_enemies.Count != 0)
                {
                    if (_currentTarget != null)
                    {
                        RotateToTarget();
                        Fire();
                    }
                    else
                    {
                        FindNearestTarget();
                    }
                }
            }

            public void Dispose()
            {
                _view.OnEnemyEnter -= AddEnemy;
                _view.OnEnemyExit -= RemoveEnemy;
            }

            public void SetPosition(Vector3 position)
            {
                _view.transform.position = position;
            }

            private void AddEnemy(EnemyView enemy)
            {
                _enemies.Add(enemy);
                enemy.OnEnemyDied += RemoveEnemy;
            }

            private void RemoveEnemy(EnemyView enemy)
            { 
                _enemies.Remove(enemy);

                 if (_currentTarget == enemy)
                 {
                     _currentTarget = null;
                 }
                 
                 enemy.OnEnemyDied -= RemoveEnemy;
            }
            
            
            private void FindNearestTarget()
            {
                EnemyView nearestEnemy = null;
                float minDistance = float.MaxValue;

                foreach (EnemyView enemy in _enemies)
                {
                    float distance = Vector3.Distance(_view.transform.position, enemy.transform.position);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestEnemy = enemy;
                    }
                }

                if (nearestEnemy != null)
                {
                    _tempTarget = nearestEnemy;
                    _currentTarget = nearestEnemy;
                }
                else
                {
                    _tempTarget = null;
                    _currentTarget = null;
                }
            }
            
            private void RotateToTarget()
            {
                Vector3 direction = _currentTarget.transform.position - _view.transform.position;
                direction.y = 0f;

                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    _view.transform.rotation = Quaternion.Lerp(_view.transform.rotation, targetRotation,
                        Time.deltaTime * _tower.RotateSpeed);
                }
            }

            protected virtual void Fire()
            {
                if (_tower.CanAttack())
                {
                    BaseProjectile projectile = _projectilePool.Get();
                    projectile.SetSpeed(_tower.ProjectileSpeed);
                    projectile.SetDamage(_tower.Damage);
                    projectile.SetRotation(_view.FirePosition.rotation);
                    projectile.SetPosition(_view.FirePosition.position);
                }
            }
        }
    }
