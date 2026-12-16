using TimeToBuild.Facilities;
using TimeToBuild.PartData;

namespace TimeToBuild.Core
{
    [KSPScenario(ScenarioCreationOptions.AddToAllGames, new GameScenes[] { GameScenes.SPACECENTER, GameScenes.EDITOR, GameScenes.LOADING, GameScenes.LOADINGBUFFER, GameScenes.FLIGHT })]
    public class TimeToBuildScenario : ScenarioModule
    {
        public double EditorStartTime = -1;
        public BuildFacility BuildFacilityVAB { get; private set; }
        public BuildFacility BuildFacilitySPH { get; private set; }
        public ResearchFacility ResearchFacility { get; private set; }
        public PartTracker PartTracker { get; private set; }
        public PartStore PartStore { get; private set; }

        public override void OnLoad(ConfigNode node)
        {
            base.OnLoad(node);

            if (node.HasValue("EditorStartTime")) EditorStartTime = double.Parse(node.GetValue("EditorStartTime"));

            BuildFacilityVAB = new BuildFacility(SpaceCenterFacility.VehicleAssemblyBuilding);
            if (node.HasNode("BuildFacilityVAB")) BuildFacilityVAB.Load(node.GetNode("BuildFacilityVAB"));
            StartCoroutine(BuildFacilityVAB.UpdateWorkItems_Coroutine());

            BuildFacilitySPH = new BuildFacility(SpaceCenterFacility.SpaceplaneHangar);
            if (node.HasNode("BuildFacilitySPH")) BuildFacilitySPH.Load(node.GetNode("BuildFacilitySPH"));
            StartCoroutine(BuildFacilitySPH.UpdateWorkItems_Coroutine());

            ResearchFacility = new ResearchFacility();
            if (node.HasNode("ResearchFacility")) ResearchFacility.Load(node.GetNode("ResearchFacility"));
            StartCoroutine(ResearchFacility.UpdateWorkItems_Coroutine());

            PartTracker = new PartTracker();
            if (node.HasNode("PartTracker")) PartTracker.Load(node.GetNode("PartTracker"));

            PartStore = new PartStore();
            if (node.HasNode("PartStore")) PartStore.Load(node.GetNode("PartStore"));
        }

        public override void OnSave(ConfigNode node)
        {
            base.OnSave(node);

            node.AddValue("EditorStartTime", EditorStartTime);

            if (!(BuildFacilityVAB is null)) node.AddNode("BuildFacilityVAB", BuildFacilityVAB.Save());
            if (!(BuildFacilitySPH is null)) node.AddNode("BuildFacilitySPH", BuildFacilitySPH.Save());
            if (!(ResearchFacility is null)) node.AddNode("ResearchFacility", ResearchFacility.Save());
            if (!(PartTracker is null)) node.AddNode("PartTracker", PartTracker.Save());
            if (!(PartStore is null)) node.AddNode("PartStore", PartStore.Save());
        }
    }
}