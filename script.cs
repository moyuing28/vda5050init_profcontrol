namespace ProfControl
{
    public class VDA5050Init : ISystemInit
    {
        public void Init()
        {
            var property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("VDA5050");
            var detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.Title);

            property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("manufacturer");
            detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.TextBox);
            property.SavePropertyAdd(SerializeModeEnum.All);

            property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("serialNumber");
            detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.TextBox);
            property.SavePropertyAdd(SerializeModeEnum.All);

            property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("version");
            detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.TextBox);
            property.SavePropertyAdd(SerializeModeEnum.All);

            var propertyDouble = GlobalPropertyHelper.GPropertyFactory<Agv, double>("allowedDeviationXY");
            propertyDouble.PropertyAdd(WorkSystemModeEnum.EditMode);
            propertyDouble.SavePropertyAdd(SerializeModeEnum.All);

            propertyDouble = GlobalPropertyHelper.GPropertyFactory<Agv, double>("allowedDeviationTheta");
            propertyDouble.PropertyAdd(WorkSystemModeEnum.EditMode);
            propertyDouble.SavePropertyAdd(SerializeModeEnum.All);

            property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("mapId");
            detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.TextBox);
            property.SavePropertyAdd(SerializeModeEnum.All);

            property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("lastIdRecord");
            detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.TextBox);

            var propertyBool = GlobalPropertyHelper.GPropertyFactory<Agv, bool>("eventAdded");
            detail = propertyBool.PropertyAdd(WorkSystemModeEnum.EditMode);

            property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("parkingstaID");
            detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.TextBox);
            property.SavePropertyAdd(SerializeModeEnum.All);

            property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("homestaID");
            detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.TextBox);
            property.SavePropertyAdd(SerializeModeEnum.All);

            property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("hhy");
            detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.TextBox);
            property.SavePropertyAdd(SerializeModeEnum.All);

            //AGV地图尺寸变更配置：载货（pick完成）时改为配置的长宽，空载（drop完成）时恢复初始长宽
            property = GlobalPropertyHelper.GPropertyFactory<Agv, string>("AGV尺寸变更");
            detail = property.PropertyAdd(WorkSystemModeEnum.EditMode);
            detail.SetControlType(PropertyCtrlEnum.Title);

            propertyDouble = GlobalPropertyHelper.GPropertyFactory<Agv, double>("变更后长度");
            propertyDouble.PropertyAdd(WorkSystemModeEnum.EditMode);
            propertyDouble.SavePropertyAdd(SerializeModeEnum.All);

            propertyDouble = GlobalPropertyHelper.GPropertyFactory<Agv, double>("变更后宽度");
            propertyDouble.PropertyAdd(WorkSystemModeEnum.EditMode);
            propertyDouble.SavePropertyAdd(SerializeModeEnum.All);


            API.QuickGProperty<IAgv, string>("staID", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.TextBox, false);
            API.QuickGProperty<IAgv, string>("staAction", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.TextBox, false);
            API.QuickGProperty<IAgv, string>("ActionType", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.TextBox, false);
            API.QuickGProperty<IAgv, string>("ActionState", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.TextBox, false);
            API.QuickGProperty<IAgv, string>("returnstaID", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.TextBox, false);
            API.QuickGProperty<IAgv, bool>("前车电机报警", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.CheckBox, false);
            API.QuickGProperty<IAgv, bool>("后车电机报警", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.CheckBox, false);
            API.QuickGProperty<IAgv, bool>("机器人tcp断联", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.CheckBox, false);
            API.QuickGProperty<IAgv, bool>("前车障碍物报警", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.CheckBox, false);
            API.QuickGProperty<IAgv, bool>("后车障碍物报警", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.CheckBox, false);
            API.QuickGProperty<IAgv, bool>("RTK未收敛", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.CheckBox, false);
            API.QuickGProperty<IAgv, bool>("RTK数据断流", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.CheckBox, false);
            API.QuickGProperty<IAgv, bool>("IO盒数据断流", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.CheckBox, false);
            API.QuickGProperty<IAgv, bool>("车轮识别超时", Dispatch.PPT.PropertyDetail.PropertyCtrlEnum.CheckBox, false);
        }

        public void Dispose()
        {

        }

    }
}          