using UnityEngine;
using Zenject;

public class LocationInstaller : MonoInstaller
{
    public GameObject sourceBuildingPrefab;
    public Hero farmer;
    public UIController controller;
    public override void InstallBindings()
    {
        Container.Bind<Hero>().FromInstance(farmer).AsCached();
        Container.Bind<UIController>().FromInstance(controller).AsSingle();
        Farm sourceBuilding = Container.InstantiatePrefabForComponent<Farm>(sourceBuildingPrefab, sourceBuildingPrefab.transform.position, Quaternion.identity, null);
        Container.Bind<Farm>().FromInstance(sourceBuilding).AsCached().NonLazy();
       
    }
}
