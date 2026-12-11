This file documents where to attach the combat scripts and basic setup steps.

Files added
- Assets/Scripts/HealthSystem.cs — core health logic, exposes `OnDeath` event.
- Assets/Scripts/PlayerCombat.cs — player sword attack, cooldown, knockback.
- Assets/Scripts/EnemyAI.cs — simple enemy follow, contact damage, death handling.

Setup steps

1) Player setup
- Attach `HealthSystem` to the Player GameObject. Check `isPlayer = true`.
- Add a `Slider` (UI) for player health and assign it to the `healthSlider` field.
- Add a `Rigidbody2D` and a Collider2D to the Player.
- Attach `PlayerCombat` to the Player. Create an empty child Transform named "AttackPoint" and assign it to `attackPoint`.
- Set `enemyLayers` to the layer(s) your enemies use.

2) Enemy setup
- Create an Enemy prefab with a `SpriteRenderer`, `Rigidbody2D` (set Body Type to Dynamic), and a Collider2D.
- Attach `HealthSystem` and `EnemyAI` to the Enemy prefab.
- Configure `HealthSystem.maxHealth` on the enemy.
- Optionally add an `Animator` with a `Die` trigger and `Hurt` trigger; `EnemyAI` and `HealthSystem` will use them if present.

3) Animator
- For enemies create an Animator with states for Idle/Walk/Hurt/Die. Use triggers `Hurt` and `Die` and a float `Speed` to play movement animations.

4) Tags and Layers
- Tag the player GameObject with tag `Player` (used by `EnemyAI` to find the player).
- Put enemies on a dedicated layer and set that layer on the `PlayerCombat.enemyLayers` mask.

Notes
- All scripts use 2D physics (Rigidbody2D / Collider2D).
- `HealthSystem.OnDeath` is invoked when health reaches zero — `EnemyAI` subscribes to that to play death animation and clean up.
- Tweak `knockbackForce`, `attackRange`, `attackCooldown`, and `speed` to taste.
