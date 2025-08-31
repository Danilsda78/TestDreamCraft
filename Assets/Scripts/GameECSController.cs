using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameECSController : ECSController
{
    [Header("Player")]
    [SerializeField] private PlayerView _playerPrefab;
    [SerializeField] private GameObject _mousePrefab;
    [Header("Enemy")]
    [SerializeField] private List<EnemyView> _enemyPrefabList;
    [Header("Bullet")]
    [SerializeField] private GameObject _bulletPistoletPrefab;
    [SerializeField] private GameObject _bulletAutomatPrefab;
    [Header("Ui")]
    [SerializeField] private Button _buttonPistolet;
    [SerializeField] private Button _buttonAutomat;
    [SerializeField] private Button _Reset;

    protected override void InitializeSystems()
    {
        _systemManager.AddSystem(new PlayerSystem(_playerPrefab, _mousePrefab));
        _systemManager.AddSystem(new InputDirectionSystem());
        _systemManager.AddSystem(new MovementSystem());
        _systemManager.AddSystem(new MouseSetPositionSystem());
        _systemManager.AddSystem(new RotationSystem());
        _systemManager.AddSystem(new ShootSystem());
        _systemManager.AddSystem(new SpawnEnemySystem(_enemyPrefabList));
        _systemManager.AddSystem(new EnemyFollowSystem());
        _systemManager.AddSystem(new ChangeWeaponsSystem(_buttonPistolet, _buttonAutomat, _bulletPistoletPrefab, _bulletAutomatPrefab));
        _systemManager.AddSystem(new DamageSystem());
    }

    protected override void InitializeEntities()
    {
        _Reset.onClick.AddListener(ReloadScene);
    }

    private void ReloadScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }
}
