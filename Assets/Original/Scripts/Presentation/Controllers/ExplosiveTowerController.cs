using Original.Scripts.Domain.Entity;
using Original.Scripts.Domain.Entity.Projectiles;
using Original.Scripts.Domain.Interfaces;
using Original.Scripts.Presentation.View;
using UnityEngine;

namespace Original.Scripts.Presentation.Controllers
 {
     public class ExplosiveTowerController : TowerController
     {
         private readonly ExplosiveTower _explosiveTower;
         public ExplosiveTowerController(ExplosiveTower tower, TowerView view,
             IPoolObject<BaseProjectile> projectilePool) : base(tower, view, projectilePool)
         {
             _explosiveTower = tower;
         }

         protected override void Fire()
         {
             if (_tower.CanAttack())
             {
                 ExplosiveProjectile projectile = (ExplosiveProjectile)_projectilePool.Get();
                 Vector3 targetPos = _currentTarget.transform.position;
                 
                 projectile.SetDamage(_tower.Damage);
                 projectile.SetSpeed(_tower.ProjectileSpeed);
                 projectile.SetExplosionRadius(_explosiveTower.ExplosionRadius);
                 
                 projectile.Launch(_view.FirePosition.position, targetPos);
             }
         }
     }
 }
