using UnityEngine;
using Zenject;

public class LocationInstaller : MonoInstaller
{
    public GameObject sourceBuildingPrefab;
    public Hero farmer;
    public UIController uIcontroller;
    public GameController gameController;
    public GameObject shopPanel;
    public PermanentBonuses bonusContainer;
    public override void InstallBindings()
    {
        Container.Bind<Hero>().FromInstance(farmer).AsCached();
        Container.Bind<UIController>().FromInstance(uIcontroller).AsSingle();
        Container.Bind<GameController>().FromInstance(gameController).AsSingle();
        Container.Bind<PermanentBonuses>().FromInstance(bonusContainer).AsSingle();
        Farm sourceBuilding = Container.InstantiatePrefabForComponent<Farm>(sourceBuildingPrefab, sourceBuildingPrefab.transform.position, Quaternion.identity, null);
        Container.Bind<Farm>().FromInstance(sourceBuilding).AsCached().NonLazy();
        Container.Bind<GameObject>().FromInstance(shopPanel).AsSingle();
    }
}
