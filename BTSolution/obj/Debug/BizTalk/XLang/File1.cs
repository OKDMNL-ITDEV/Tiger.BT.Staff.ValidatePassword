
#pragma warning disable 162

namespace Tiger.BT.Staff.Validate
{

    [Microsoft.XLANGs.BaseTypes.PortTypeOperationAttribute(
        "ValidateByName",
        new System.Type[]{
            typeof(Tiger.BT.Staff.Validate.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest), 
            typeof(Tiger.BT.Staff.Validate.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse)
        },
        new string[]{
        }
    )]
    [Microsoft.XLANGs.BaseTypes.PortTypeAttribute(Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal, "")]
    [System.SerializableAttribute]
    sealed internal class PortType_ValidateByName : Microsoft.BizTalk.XLANGs.BTXEngine.BTXPortBase
    {
        public PortType_ValidateByName(int portInfo, Microsoft.XLANGs.Core.IServiceProxy s)
            : base(portInfo, s)
        { }
        public PortType_ValidateByName(PortType_ValidateByName p)
            : base(p)
        { }

        public override Microsoft.XLANGs.Core.PortBase Clone()
        {
            PortType_ValidateByName p = new PortType_ValidateByName(this);
            return p;
        }

        public static readonly Microsoft.XLANGs.BaseTypes.EXLangSAccess __access = Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal;
        #region port reflection support
        static public Microsoft.XLANGs.Core.OperationInfo ValidateByName = new Microsoft.XLANGs.Core.OperationInfo
        (
            "ValidateByName",
            System.Web.Services.Description.OperationFlow.RequestResponse,
            typeof(PortType_ValidateByName),
            typeof(__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest),
            typeof(__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse),
            new System.Type[]{},
            new string[]{}
        );
        static public System.Collections.Hashtable OperationsInformation
        {
            get
            {
                System.Collections.Hashtable h = new System.Collections.Hashtable();
                h[ "ValidateByName" ] = ValidateByName;
                return h;
            }
        }
        #endregion // port reflection support
    }

    [Microsoft.XLANGs.BaseTypes.PortTypeOperationAttribute(
        "ValidateByStaffID",
        new System.Type[]{
            typeof(Tiger.BT.Staff.Validate.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest), 
            typeof(Tiger.BT.Staff.Validate.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse)
        },
        new string[]{
        }
    )]
    [Microsoft.XLANGs.BaseTypes.PortTypeAttribute(Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal, "")]
    [System.SerializableAttribute]
    sealed internal class PortType_ValidateByStaffID : Microsoft.BizTalk.XLANGs.BTXEngine.BTXPortBase
    {
        public PortType_ValidateByStaffID(int portInfo, Microsoft.XLANGs.Core.IServiceProxy s)
            : base(portInfo, s)
        { }
        public PortType_ValidateByStaffID(PortType_ValidateByStaffID p)
            : base(p)
        { }

        public override Microsoft.XLANGs.Core.PortBase Clone()
        {
            PortType_ValidateByStaffID p = new PortType_ValidateByStaffID(this);
            return p;
        }

        public static readonly Microsoft.XLANGs.BaseTypes.EXLangSAccess __access = Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal;
        #region port reflection support
        static public Microsoft.XLANGs.Core.OperationInfo ValidateByStaffID = new Microsoft.XLANGs.Core.OperationInfo
        (
            "ValidateByStaffID",
            System.Web.Services.Description.OperationFlow.RequestResponse,
            typeof(PortType_ValidateByStaffID),
            typeof(__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest),
            typeof(__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse),
            new System.Type[]{},
            new string[]{}
        );
        static public System.Collections.Hashtable OperationsInformation
        {
            get
            {
                System.Collections.Hashtable h = new System.Collections.Hashtable();
                h[ "ValidateByStaffID" ] = ValidateByStaffID;
                return h;
            }
        }
        #endregion // port reflection support
    }
    //#line 182 "C:\Users\omk0029.cyk\Documents\SourceCode\Tiger.BT.Staff.ValidatePassword\BTSolution\Orchestrations\ValidateByName.odx"
    [Microsoft.XLANGs.BaseTypes.StaticSubscriptionAttribute(
        0, "Port_UnlockByName", "ValidateByName", -1, -1, true
    )]
    [Microsoft.XLANGs.BaseTypes.ServicePortsAttribute(
        new Microsoft.XLANGs.BaseTypes.EXLangSParameter[] {
            Microsoft.XLANGs.BaseTypes.EXLangSParameter.ePort|Microsoft.XLANGs.BaseTypes.EXLangSParameter.eImplements
        },
        new System.Type[] {
            typeof(Tiger.BT.Staff.Validate.PortType_ValidateByName)
        },
        new System.String[] {
            "Port_UnlockByName"
        },
        new System.Type[] {
            null
        }
    )]
    [Microsoft.XLANGs.BaseTypes.ServiceCallTreeAttribute(
        new System.Type[] {
        },
        new System.Type[] {
        },
        new System.Type[] {
        }
    )]
    [Microsoft.XLANGs.BaseTypes.ServiceAttribute(
        Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal,
        Microsoft.XLANGs.BaseTypes.EXLangSServiceInfo.eNone
    )]
    [System.SerializableAttribute]
    [Microsoft.XLANGs.BaseTypes.BPELExportableAttribute(false)]
    sealed internal class ValidateByName : Microsoft.BizTalk.XLANGs.BTXEngine.BTXService
    {
        public static readonly Microsoft.XLANGs.BaseTypes.EXLangSAccess __access = Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal;
        public static readonly bool __execable = false;
        [Microsoft.XLANGs.BaseTypes.CallCompensationAttribute(
            Microsoft.XLANGs.BaseTypes.EXLangSCallCompensationInfo.eNone,
            new System.String[] {
            },
            new System.String[] {
            }
        )]
        public static void __bodyProxy()
        {
        }
        private static System.Guid _serviceId = Microsoft.XLANGs.Core.HashHelper.HashServiceType(typeof(ValidateByName));
        private static volatile System.Guid[] _activationSubIds;

        private static new object _lockIdentity = new object();

        public static System.Guid UUID { get { return _serviceId; } }
        public override System.Guid ServiceId { get { return UUID; } }

        protected override System.Guid[] ActivationSubGuids
        {
            get { return _activationSubIds; }
            set { _activationSubIds = value; }
        }

        protected override object StaleStateLock
        {
            get { return _lockIdentity; }
        }

        protected override bool HasActivation { get { return true; } }

        internal bool IsExeced = false;

        static ValidateByName()
        {
            Microsoft.BizTalk.XLANGs.BTXEngine.BTXService.CacheStaticState( _serviceId );
        }

        private void ConstructorHelper()
        {
            _segments = new Microsoft.XLANGs.Core.Segment[] {
                new Microsoft.XLANGs.Core.Segment( new Microsoft.XLANGs.Core.Segment.SegmentCode(this.segment0), 0, 0, 0),
                new Microsoft.XLANGs.Core.Segment( new Microsoft.XLANGs.Core.Segment.SegmentCode(this.segment1), 1, 1, 1),
                new Microsoft.XLANGs.Core.Segment( new Microsoft.XLANGs.Core.Segment.SegmentCode(this.segment2), 1, 2, 2)
            };

            _Locks = 0;
            _rootContext = new __ValidateByName_root_0(this);
            _stateMgrs = new Microsoft.XLANGs.Core.IStateManager[3];
            _stateMgrs[0] = _rootContext;
            FinalConstruct();
        }

        public ValidateByName(System.Guid instanceId, Microsoft.BizTalk.XLANGs.BTXEngine.BTXSession session, Microsoft.BizTalk.XLANGs.BTXEngine.BTXEvents tracker)
            : base(instanceId, session, "ValidateByName", tracker)
        {
            ConstructorHelper();
        }

        public ValidateByName(int callIndex, System.Guid instanceId, Microsoft.BizTalk.XLANGs.BTXEngine.BTXService parent)
            : base(callIndex, instanceId, parent, "ValidateByName")
        {
            ConstructorHelper();
        }

        private const string _symInfo = @"
<XsymFile>
<ProcessFlow xmlns:om='http://schemas.microsoft.com/BizTalk/2003/DesignerData'>      <shapeType>RootShape</shapeType>      <ShapeID>e28edf76-084d-45df-8b17-aa692043e460</ShapeID>      
<children>                          
<ShapeInfo>      <shapeType>ReceiveShape</shapeType>      <ShapeID>1a64d02e-b99f-49a9-909f-d3ed6dfabdfd</ShapeID>      <ParentLink>ServiceBody_Statement</ParentLink>                <shapeText>Receive_UnlockByName_RQ</shapeText>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>ScopeShape</shapeType>      <ShapeID>73ddf4cb-153d-44ed-9410-818f9bc55898</ShapeID>      <ParentLink>ServiceBody_Statement</ParentLink>                <shapeText>Scope_StaffPinReset</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>ConstructShape</shapeType>      <ShapeID>d69b6b8a-bc6b-44f3-9491-f0017bb4c01a</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>ConstructMessage_CheckStatus</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>MessageAssignmentShape</shapeType>      <ShapeID>9c99e570-0f3d-4701-ae7e-6c8eb8facd21</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>MessageAssignment_CheckStatus_Type</shapeText>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>MessageRefShape</shapeType>      <ShapeID>e30bface-6736-4368-b682-5a2408c1a820</ShapeID>      <ParentLink>Construct_MessageRef</ParentLink>                  
<children>                </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>ConstructShape</shapeType>      <ShapeID>90bf927a-fbf5-4689-8188-fd6ead68cd4c</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>ConstructMessage_ValidateByName_RS_Type</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>MessageRefShape</shapeType>      <ShapeID>6b07c41c-7baa-4dd8-b632-a3c89e315d15</ShapeID>      <ParentLink>Construct_MessageRef</ParentLink>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>TransformShape</shapeType>      <ShapeID>04f43242-50a3-42f3-86e5-7a915abdca30</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>Transform_ResetPinRS_To_StaffPinResetRS</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>MessagePartRefShape</shapeType>      <ShapeID>f2bfad43-0652-48db-a1a5-143aec113f7b</ShapeID>      <ParentLink>Transform_OutputMessagePartRef</ParentLink>                <shapeText>MessagePartReference_2</shapeText>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>MessagePartRefShape</shapeType>      <ShapeID>151e19b0-764a-43cd-a579-a6f3330ed0ce</ShapeID>      <ParentLink>Transform_InputMessagePartRef</ParentLink>                <shapeText>MessagePartReference_1</shapeText>                  
<children>                </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>SendShape</shapeType>      <ShapeID>c1d62995-1ed5-4be8-a381-82d1e4685e6a</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>Send_UnlockByName_RS</shapeText>                  
<children>                </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                  </children>
  </ProcessFlow><Metadata>

<TrkMetadata>
<ActionName>'ValidateByName'</ActionName><IsAtomic>0</IsAtomic><Line>182</Line><Position>14</Position><ShapeID>'e211a116-cb8b-44e7-a052-0de295aa0001'</ShapeID>
</TrkMetadata>

<TrkMetadata>
<Line>194</Line><Position>22</Position><ShapeID>'1a64d02e-b99f-49a9-909f-d3ed6dfabdfd'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_ValidateByName_RQ_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameRequest</schema><direction>Out</direction></MsgInfo>
</Messages>
</TrkMetadata>

<TrkMetadata>
<ActionName>'??__scope34'</ActionName><IsAtomic>0</IsAtomic><Line>198</Line><Position>13</Position><ShapeID>'73ddf4cb-153d-44ed-9410-818f9bc55898'</ShapeID>
<Messages>
</Messages>
</TrkMetadata>

<TrkMetadata>
<Line>203</Line><Position>21</Position><ShapeID>'d69b6b8a-bc6b-44f3-9491-f0017bb4c01a'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_CheckStatus_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus</schema><direction>Out</direction></MsgInfo>
</Messages>
</TrkMetadata>

<TrkMetadata>
<Line>210</Line><Position>21</Position><ShapeID>'90bf927a-fbf5-4689-8188-fd6ead68cd4c'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_ValidateByName_RS_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameResponse</schema><direction>Out</direction></MsgInfo>
	<MsgInfo><name>Msg_CheckStatus_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus</schema><direction>In</direction></MsgInfo>
</Messages>
</TrkMetadata>

<TrkMetadata>
<Line>216</Line><Position>21</Position><ShapeID>'c1d62995-1ed5-4be8-a381-82d1e4685e6a'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_ValidateByName_RS_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameResponse</schema><direction>Out</direction></MsgInfo>
</Messages>
</TrkMetadata>
</Metadata>
</XsymFile>";

        public override string odXml { get { return _symODXML; } }

        private const string _symODXML = @"
<?xml version='1.0' encoding='utf-8' standalone='yes'?>
<om:MetaModel MajorVersion='1' MinorVersion='3' Core='2b131234-7959-458d-834f-2dc0769ce683' ScheduleModel='66366196-361d-448d-976f-cab5e87496d2' xmlns:om='http://schemas.microsoft.com/BizTalk/2003/DesignerData'>
    <om:Element Type='Module' OID='15d36a3e-1aab-4f93-bba5-bbf28a9223a7' LowerBound='1.1' HigherBound='52.1'>
        <om:Property Name='ReportToAnalyst' Value='True' />
        <om:Property Name='Name' Value='Tiger.BT.Staff.Validate' />
        <om:Property Name='Signal' Value='False' />
        <om:Element Type='PortType' OID='9f9d431b-859d-428f-8387-46c313ed7439' ParentLink='Module_PortType' LowerBound='4.1' HigherBound='11.1'>
            <om:Property Name='Synchronous' Value='True' />
            <om:Property Name='TypeModifier' Value='Internal' />
            <om:Property Name='ReportToAnalyst' Value='True' />
            <om:Property Name='Name' Value='PortType_ValidateByName' />
            <om:Property Name='Signal' Value='True' />
            <om:Element Type='OperationDeclaration' OID='9f07af2e-7e26-4c8e-b5a5-47303441878c' ParentLink='PortType_OperationDeclaration' LowerBound='6.1' HigherBound='10.1'>
                <om:Property Name='OperationType' Value='RequestResponse' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='ValidateByName' />
                <om:Property Name='Signal' Value='True' />
                <om:Element Type='MessageRef' OID='878b3c78-323c-4d3c-8490-9b40bd936cfd' ParentLink='OperationDeclaration_RequestMessageRef' LowerBound='8.13' HigherBound='8.80'>
                    <om:Property Name='Ref' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameRequest' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Request' />
                    <om:Property Name='Signal' Value='True' />
                </om:Element>
                <om:Element Type='MessageRef' OID='50f89466-fc90-4b78-9fe5-73afb75951d6' ParentLink='OperationDeclaration_ResponseMessageRef' LowerBound='8.82' HigherBound='8.150'>
                    <om:Property Name='Ref' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameResponse' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Response' />
                    <om:Property Name='Signal' Value='True' />
                </om:Element>
            </om:Element>
        </om:Element>
        <om:Element Type='ServiceDeclaration' OID='4f9f4fa0-1fc5-4bc6-b291-ceb2ec51c953' ParentLink='Module_ServiceDeclaration' LowerBound='11.1' HigherBound='51.1'>
            <om:Property Name='InitializedTransactionType' Value='False' />
            <om:Property Name='IsInvokable' Value='False' />
            <om:Property Name='TypeModifier' Value='Internal' />
            <om:Property Name='ReportToAnalyst' Value='True' />
            <om:Property Name='Name' Value='ValidateByName' />
            <om:Property Name='Signal' Value='True' />
            <om:Element Type='VariableDeclaration' OID='2dfe7712-41ac-475d-a728-97d95f5666a1' ParentLink='ServiceDeclaration_VariableDeclaration' LowerBound='19.1' HigherBound='20.1'>
                <om:Property Name='UseDefaultConstructor' Value='True' />
                <om:Property Name='Type' Value='CheckStatus' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='varCheckStatus' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='VariableDeclaration' OID='674e8afd-5229-4868-8c23-71cac95c42a9' ParentLink='ServiceDeclaration_VariableDeclaration' LowerBound='20.1' HigherBound='21.1'>
                <om:Property Name='UseDefaultConstructor' Value='True' />
                <om:Property Name='Type' Value='Tiger.BT.Staff.ADServices.ADService' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='varAdServices' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='MessageDeclaration' OID='4722554a-92b7-44bb-9b04-88aa2f3df243' ParentLink='ServiceDeclaration_MessageDeclaration' LowerBound='16.1' HigherBound='17.1'>
                <om:Property Name='Type' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameResponse' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Msg_ValidateByName_RS_Type' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='MessageDeclaration' OID='a29360f1-8823-440b-9cb7-b9ef4b3628d7' ParentLink='ServiceDeclaration_MessageDeclaration' LowerBound='17.1' HigherBound='18.1'>
                <om:Property Name='Type' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameRequest' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Msg_ValidateByName_RQ_Type' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='MessageDeclaration' OID='0446a26d-c049-4e12-8e6c-acf7792315ef' ParentLink='ServiceDeclaration_MessageDeclaration' LowerBound='18.1' HigherBound='19.1'>
                <om:Property Name='Type' Value='Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Msg_CheckStatus_Type' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='ServiceBody' OID='e28edf76-084d-45df-8b17-aa692043e460' ParentLink='ServiceDeclaration_ServiceBody'>
                <om:Property Name='Signal' Value='False' />
                <om:Element Type='Receive' OID='1a64d02e-b99f-49a9-909f-d3ed6dfabdfd' ParentLink='ServiceBody_Statement' LowerBound='23.1' HigherBound='27.1'>
                    <om:Property Name='Activate' Value='True' />
                    <om:Property Name='PortName' Value='Port_UnlockByName' />
                    <om:Property Name='MessageName' Value='Msg_ValidateByName_RQ_Type' />
                    <om:Property Name='OperationName' Value='ValidateByName' />
                    <om:Property Name='OperationMessageName' Value='Request' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Receive_UnlockByName_RQ' />
                    <om:Property Name='Signal' Value='True' />
                </om:Element>
                <om:Element Type='Scope' OID='73ddf4cb-153d-44ed-9410-818f9bc55898' ParentLink='ServiceBody_Statement' LowerBound='27.1' HigherBound='49.1'>
                    <om:Property Name='InitializedTransactionType' Value='True' />
                    <om:Property Name='IsSynchronized' Value='False' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Scope_StaffPinReset' />
                    <om:Property Name='Signal' Value='True' />
                    <om:Element Type='Construct' OID='d69b6b8a-bc6b-44f3-9491-f0017bb4c01a' ParentLink='ComplexStatement_Statement' LowerBound='32.1' HigherBound='39.1'>
                        <om:Property Name='ReportToAnalyst' Value='True' />
                        <om:Property Name='Name' Value='ConstructMessage_CheckStatus' />
                        <om:Property Name='Signal' Value='True' />
                        <om:Element Type='MessageAssignment' OID='9c99e570-0f3d-4701-ae7e-6c8eb8facd21' ParentLink='ComplexStatement_Statement' LowerBound='35.1' HigherBound='38.1'>
                            <om:Property Name='Expression' Value='varCheckStatus = varAdServices.ValidatePasswordByUserName(Msg_ValidateByName_RQ_Type.UserName,Msg_ValidateByName_RQ_Type.Password);&#xD;&#xA;Msg_CheckStatus_Type = varCheckStatus;&#xD;&#xA;' />
                            <om:Property Name='ReportToAnalyst' Value='False' />
                            <om:Property Name='Name' Value='MessageAssignment_CheckStatus_Type' />
                            <om:Property Name='Signal' Value='True' />
                        </om:Element>
                        <om:Element Type='MessageRef' OID='e30bface-6736-4368-b682-5a2408c1a820' ParentLink='Construct_MessageRef' LowerBound='33.31' HigherBound='33.51'>
                            <om:Property Name='Ref' Value='Msg_CheckStatus_Type' />
                            <om:Property Name='ReportToAnalyst' Value='True' />
                            <om:Property Name='Signal' Value='False' />
                        </om:Element>
                    </om:Element>
                    <om:Element Type='Construct' OID='90bf927a-fbf5-4689-8188-fd6ead68cd4c' ParentLink='ComplexStatement_Statement' LowerBound='39.1' HigherBound='45.1'>
                        <om:Property Name='ReportToAnalyst' Value='True' />
                        <om:Property Name='Name' Value='ConstructMessage_ValidateByName_RS_Type' />
                        <om:Property Name='Signal' Value='True' />
                        <om:Element Type='MessageRef' OID='6b07c41c-7baa-4dd8-b632-a3c89e315d15' ParentLink='Construct_MessageRef' LowerBound='40.31' HigherBound='40.57'>
                            <om:Property Name='Ref' Value='Msg_ValidateByName_RS_Type' />
                            <om:Property Name='ReportToAnalyst' Value='True' />
                            <om:Property Name='Signal' Value='False' />
                        </om:Element>
                        <om:Element Type='Transform' OID='04f43242-50a3-42f3-86e5-7a915abdca30' ParentLink='ComplexStatement_Statement' LowerBound='42.1' HigherBound='44.1'>
                            <om:Property Name='ClassName' Value='Tiger.BT.Staff.ValidatePassword.Maps.CheckStatus_ByName' />
                            <om:Property Name='ReportToAnalyst' Value='True' />
                            <om:Property Name='Name' Value='Transform_ResetPinRS_To_StaffPinResetRS' />
                            <om:Property Name='Signal' Value='True' />
                            <om:Element Type='MessagePartRef' OID='f2bfad43-0652-48db-a1a5-143aec113f7b' ParentLink='Transform_OutputMessagePartRef' LowerBound='43.36' HigherBound='43.62'>
                                <om:Property Name='MessageRef' Value='Msg_ValidateByName_RS_Type' />
                                <om:Property Name='ReportToAnalyst' Value='True' />
                                <om:Property Name='Name' Value='MessagePartReference_2' />
                                <om:Property Name='Signal' Value='False' />
                            </om:Element>
                            <om:Element Type='MessagePartRef' OID='151e19b0-764a-43cd-a579-a6f3330ed0ce' ParentLink='Transform_InputMessagePartRef' LowerBound='43.123' HigherBound='43.143'>
                                <om:Property Name='MessageRef' Value='Msg_CheckStatus_Type' />
                                <om:Property Name='ReportToAnalyst' Value='True' />
                                <om:Property Name='Name' Value='MessagePartReference_1' />
                                <om:Property Name='Signal' Value='False' />
                            </om:Element>
                        </om:Element>
                    </om:Element>
                    <om:Element Type='Send' OID='c1d62995-1ed5-4be8-a381-82d1e4685e6a' ParentLink='ComplexStatement_Statement' LowerBound='45.1' HigherBound='47.1'>
                        <om:Property Name='PortName' Value='Port_UnlockByName' />
                        <om:Property Name='MessageName' Value='Msg_ValidateByName_RS_Type' />
                        <om:Property Name='OperationName' Value='ValidateByName' />
                        <om:Property Name='OperationMessageName' Value='Response' />
                        <om:Property Name='ReportToAnalyst' Value='True' />
                        <om:Property Name='Name' Value='Send_UnlockByName_RS' />
                        <om:Property Name='Signal' Value='True' />
                    </om:Element>
                </om:Element>
            </om:Element>
            <om:Element Type='PortDeclaration' OID='9ebbc4ae-3c6a-4355-b76c-3a9e28f684be' ParentLink='ServiceDeclaration_PortDeclaration' LowerBound='14.1' HigherBound='16.1'>
                <om:Property Name='PortModifier' Value='Implements' />
                <om:Property Name='Orientation' Value='Left' />
                <om:Property Name='PortIndex' Value='-1' />
                <om:Property Name='IsWebPort' Value='False' />
                <om:Property Name='OrderedDelivery' Value='False' />
                <om:Property Name='DeliveryNotification' Value='None' />
                <om:Property Name='Type' Value='Tiger.BT.Staff.Validate.PortType_ValidateByName' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Port_UnlockByName' />
                <om:Property Name='Signal' Value='True' />
                <om:Element Type='LogicalBindingAttribute' OID='f070c34c-1776-4ac9-bfa0-3c565b354519' ParentLink='PortDeclaration_CLRAttribute' LowerBound='14.1' HigherBound='15.1'>
                    <om:Property Name='Signal' Value='False' />
                </om:Element>
            </om:Element>
        </om:Element>
    </om:Element>
</om:MetaModel>
";

        [System.SerializableAttribute]
        public class __ValidateByName_root_0 : Microsoft.XLANGs.Core.ServiceContext
        {
            public __ValidateByName_root_0(Microsoft.XLANGs.Core.Service svc)
                : base(svc, "ValidateByName")
            {
            }

            public override int Index { get { return 0; } }

            public override Microsoft.XLANGs.Core.Segment InitialSegment
            {
                get { return _service._segments[0]; }
            }
            public override Microsoft.XLANGs.Core.Segment FinalSegment
            {
                get { return _service._segments[0]; }
            }

            public override int CompensationSegment { get { return -1; } }
            public override bool OnError()
            {
                Finally();
                return false;
            }

            public override void Finally()
            {
                ValidateByName __svc__ = (ValidateByName)_service;
                __ValidateByName_root_0 __ctx0__ = (__ValidateByName_root_0)(__svc__._stateMgrs[0]);

                if (__svc__.Port_UnlockByName != null)
                {
                    __svc__.Port_UnlockByName.Close(this, null);
                    __svc__.Port_UnlockByName = null;
                }
                base.Finally();
            }

            internal Microsoft.XLANGs.Core.SubscriptionWrapper __subWrapper0;
        }


        [System.SerializableAttribute]
        public class __ValidateByName_1 : Microsoft.XLANGs.Core.ExceptionHandlingContext
        {
            public __ValidateByName_1(Microsoft.XLANGs.Core.Service svc)
                : base(svc, "ValidateByName")
            {
            }

            public override int Index { get { return 1; } }

            public override bool CombineParentCommit { get { return true; } }

            public override Microsoft.XLANGs.Core.Segment InitialSegment
            {
                get { return _service._segments[1]; }
            }
            public override Microsoft.XLANGs.Core.Segment FinalSegment
            {
                get { return _service._segments[1]; }
            }

            public override int CompensationSegment { get { return -1; } }
            public override bool OnError()
            {
                Finally();
                return false;
            }

            public override void Finally()
            {
                ValidateByName __svc__ = (ValidateByName)_service;
                base.Finally();
            }

            [Microsoft.XLANGs.Core.UserVariableAttribute("Msg_ValidateByName_RS_Type")]
            public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse __Msg_ValidateByName_RS_Type;
            [Microsoft.XLANGs.Core.UserVariableAttribute("Msg_ValidateByName_RQ_Type")]
            public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest __Msg_ValidateByName_RQ_Type;
            [Microsoft.XLANGs.Core.UserVariableAttribute("Msg_CheckStatus_Type")]
            public Tiger.BT.Staff.ValidatePassword.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus __Msg_CheckStatus_Type;
            [Microsoft.XLANGs.Core.UserVariableAttribute("varCheckStatus")]
            internal CheckStatus __varCheckStatus;
            [Microsoft.XLANGs.Core.UserVariableAttribute("varAdServices")]
            internal Tiger.BT.Staff.ADServices.ADService __varAdServices;
        }


        [System.SerializableAttribute]
        public class ____scope34_2 : Microsoft.XLANGs.Core.ExceptionHandlingContext
        {
            public ____scope34_2(Microsoft.XLANGs.Core.Service svc)
                : base(svc, "??__scope34")
            {
            }

            public override int Index { get { return 2; } }

            public override bool CombineParentCommit { get { return true; } }

            public override Microsoft.XLANGs.Core.Segment InitialSegment
            {
                get { return _service._segments[2]; }
            }
            public override Microsoft.XLANGs.Core.Segment FinalSegment
            {
                get { return _service._segments[2]; }
            }

            public override int CompensationSegment { get { return -1; } }
            public override bool OnError()
            {
                Finally();
                return false;
            }

            public override void Finally()
            {
                ValidateByName __svc__ = (ValidateByName)_service;
                __ValidateByName_1 __ctx1__ = (__ValidateByName_1)(__svc__._stateMgrs[1]);

                if (__ctx1__ != null && __ctx1__.__Msg_ValidateByName_RS_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByName_RS_Type);
                    __ctx1__.__Msg_ValidateByName_RS_Type = null;
                }
                if (__ctx1__ != null && __ctx1__.__Msg_ValidateByName_RQ_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByName_RQ_Type);
                    __ctx1__.__Msg_ValidateByName_RQ_Type = null;
                }
                if (__ctx1__ != null)
                    __ctx1__.__varAdServices = null;
                if (__ctx1__ != null && __ctx1__.__Msg_CheckStatus_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_CheckStatus_Type);
                    __ctx1__.__Msg_CheckStatus_Type = null;
                }
                if (__ctx1__ != null)
                    __ctx1__.__varCheckStatus = null;
                base.Finally();
            }

        }

        private static Microsoft.XLANGs.Core.CorrelationType[] _correlationTypes = null;
        public override Microsoft.XLANGs.Core.CorrelationType[] CorrelationTypes { get { return _correlationTypes; } }

        private static System.Guid[] _convoySetIds;

        public override System.Guid[] ConvoySetGuids
        {
            get { return _convoySetIds; }
            set { _convoySetIds = value; }
        }

        public static object[] StaticConvoySetInformation
        {
            get {
                return null;
            }
        }

        [Microsoft.XLANGs.BaseTypes.LogicalBindingAttribute()]
        [Microsoft.XLANGs.BaseTypes.PortAttribute(
            Microsoft.XLANGs.BaseTypes.EXLangSParameter.eImplements
        )]
        [Microsoft.XLANGs.Core.UserVariableAttribute("Port_UnlockByName")]
        internal PortType_ValidateByName Port_UnlockByName;

        public static Microsoft.XLANGs.Core.PortInfo[] _portInfo = new Microsoft.XLANGs.Core.PortInfo[] {
            new Microsoft.XLANGs.Core.PortInfo(new Microsoft.XLANGs.Core.OperationInfo[] {PortType_ValidateByName.ValidateByName},
                                               typeof(ValidateByName).GetField("Port_UnlockByName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance),
                                               Microsoft.XLANGs.BaseTypes.Polarity.implements,
                                               false,
                                               Microsoft.XLANGs.Core.HashHelper.HashPort(typeof(ValidateByName), "Port_UnlockByName"),
                                               null)
        };

        public override Microsoft.XLANGs.Core.PortInfo[] PortInformation
        {
            get { return _portInfo; }
        }

        static public System.Collections.Hashtable PortsInformation
        {
            get
            {
                System.Collections.Hashtable h = new System.Collections.Hashtable();
                h[_portInfo[0].Name] = _portInfo[0];
                return h;
            }
        }

        public static System.Type[] InvokedServicesTypes
        {
            get
            {
                return new System.Type[] {
                    // type of each service invoked by this service
                };
            }
        }

        public static System.Type[] CalledServicesTypes
        {
            get
            {
                return new System.Type[] {
                };
            }
        }

        public static System.Type[] ExecedServicesTypes
        {
            get
            {
                return new System.Type[] {
                };
            }
        }

        public static object[] StaticSubscriptionsInformation {
            get {
                return new object[1]{
                     new object[5] { _portInfo[0], 0, null , -1, true }
                };
            }
        }

        public static Microsoft.XLANGs.RuntimeTypes.Location[] __eventLocations = new Microsoft.XLANGs.RuntimeTypes.Location[] {
            new Microsoft.XLANGs.RuntimeTypes.Location(0, "00000000-0000-0000-0000-000000000000", 1, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(1, "1a64d02e-b99f-49a9-909f-d3ed6dfabdfd", 1, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(2, "1a64d02e-b99f-49a9-909f-d3ed6dfabdfd", 1, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(3, "00000000-0000-0000-0000-000000000000", 1, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(4, "73ddf4cb-153d-44ed-9410-818f9bc55898", 1, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(5, "00000000-0000-0000-0000-000000000000", 2, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(6, "d69b6b8a-bc6b-44f3-9491-f0017bb4c01a", 2, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(7, "d69b6b8a-bc6b-44f3-9491-f0017bb4c01a", 2, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(8, "90bf927a-fbf5-4689-8188-fd6ead68cd4c", 2, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(9, "90bf927a-fbf5-4689-8188-fd6ead68cd4c", 2, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(10, "c1d62995-1ed5-4be8-a381-82d1e4685e6a", 2, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(11, "c1d62995-1ed5-4be8-a381-82d1e4685e6a", 2, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(12, "73ddf4cb-153d-44ed-9410-818f9bc55898", 1, false)
        };

        public override Microsoft.XLANGs.RuntimeTypes.Location[] EventLocations
        {
            get { return __eventLocations; }
        }

        public static Microsoft.XLANGs.RuntimeTypes.EventData[] __eventData = new Microsoft.XLANGs.RuntimeTypes.EventData[] {
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Body),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Receive),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Scope),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Construct),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Send),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Scope),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Body)
        };

        public static int[] __progressLocation0 = new int[] { 0,0,0,3,3,};
        public static int[] __progressLocation1 = new int[] { 0,0,1,1,2,2,2,4,4,4,12,3,3,3,3,};
        public static int[] __progressLocation2 = new int[] { 6,6,6,7,8,8,9,10,10,10,11,11,11,11,};

        public static int[][] __progressLocations = new int[3] [] {__progressLocation0,__progressLocation1,__progressLocation2};
        public override int[][] ProgressLocations {get {return __progressLocations;} }

        public Microsoft.XLANGs.Core.StopConditions segment0(Microsoft.XLANGs.Core.StopConditions stopOn)
        {
            Microsoft.XLANGs.Core.Segment __seg__ = _segments[0];
            Microsoft.XLANGs.Core.Context __ctx__ = (Microsoft.XLANGs.Core.Context)_stateMgrs[0];
            __ValidateByName_root_0 __ctx0__ = (__ValidateByName_root_0)_stateMgrs[0];
            __ValidateByName_1 __ctx1__ = (__ValidateByName_1)_stateMgrs[1];

            switch (__seg__.Progress)
            {
            case 0:
                Port_UnlockByName = new PortType_ValidateByName(0, this);
                __ctx__.PrologueCompleted = true;
                __ctx0__.__subWrapper0 = new Microsoft.XLANGs.Core.SubscriptionWrapper(ActivationSubGuids[0], Port_UnlockByName, this);
                if ( !PostProgressInc( __seg__, __ctx__, 1 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                if ((stopOn & Microsoft.XLANGs.Core.StopConditions.Initialized) != 0)
                    return Microsoft.XLANGs.Core.StopConditions.Initialized;
                goto case 1;
            case 1:
                __ctx1__ = new __ValidateByName_1(this);
                _stateMgrs[1] = __ctx1__;
                if ( !PostProgressInc( __seg__, __ctx__, 2 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 2;
            case 2:
                __ctx0__.StartContext(__seg__, __ctx1__);
                if ( !PostProgressInc( __seg__, __ctx__, 3 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                return Microsoft.XLANGs.Core.StopConditions.Blocked;
            case 3:
                if (!__ctx0__.CleanupAndPrepareToCommit(__seg__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if ( !PostProgressInc( __seg__, __ctx__, 4 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 4;
            case 4:
                __ctx1__.Finally();
                ServiceDone(__seg__, (Microsoft.XLANGs.Core.Context)_stateMgrs[0]);
                __ctx0__.OnCommit();
                break;
            }
            return Microsoft.XLANGs.Core.StopConditions.Completed;
        }

        public Microsoft.XLANGs.Core.StopConditions segment1(Microsoft.XLANGs.Core.StopConditions stopOn)
        {
            Microsoft.XLANGs.Core.Envelope __msgEnv__ = null;
            Microsoft.XLANGs.Core.Segment __seg__ = _segments[1];
            Microsoft.XLANGs.Core.Context __ctx__ = (Microsoft.XLANGs.Core.Context)_stateMgrs[1];
            __ValidateByName_root_0 __ctx0__ = (__ValidateByName_root_0)_stateMgrs[0];
            __ValidateByName_1 __ctx1__ = (__ValidateByName_1)_stateMgrs[1];
            ____scope34_2 __ctx2__ = (____scope34_2)_stateMgrs[2];

            switch (__seg__.Progress)
            {
            case 0:
                __ctx1__.__varCheckStatus = default(CheckStatus);
                __ctx1__.__varAdServices = default(Tiger.BT.Staff.ADServices.ADService);
                __ctx__.PrologueCompleted = true;
                if ( !PostProgressInc( __seg__, __ctx__, 1 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 1;
            case 1:
                if ( !PreProgressInc( __seg__, __ctx__, 2 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[0],__eventData[0],_stateMgrs[1].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 2;
            case 2:
                if ( !PreProgressInc( __seg__, __ctx__, 3 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[1],__eventData[1],_stateMgrs[1].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 3;
            case 3:
                if (!Port_UnlockByName.GetMessageId(__ctx0__.__subWrapper0.getSubscription(this), __seg__, __ctx1__, out __msgEnv__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if (__ctx1__.__Msg_ValidateByName_RQ_Type != null)
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByName_RQ_Type);
                __ctx1__.__Msg_ValidateByName_RQ_Type = new __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest("Msg_ValidateByName_RQ_Type", __ctx1__);
                __ctx1__.RefMessage(__ctx1__.__Msg_ValidateByName_RQ_Type);
                Port_UnlockByName.ReceiveMessage(0, __msgEnv__, __ctx1__.__Msg_ValidateByName_RQ_Type, null, (Microsoft.XLANGs.Core.Context)_stateMgrs[1], __seg__);
                if ( !PostProgressInc( __seg__, __ctx__, 4 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 4;
            case 4:
                if ( !PreProgressInc( __seg__, __ctx__, 5 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Receive);
                    __edata.Messages.Add(__ctx1__.__Msg_ValidateByName_RQ_Type);
                    __edata.PortName = @"Port_UnlockByName";
                    Tracker.FireEvent(__eventLocations[2],__edata,_stateMgrs[1].TrackDataStream );
                }
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 5;
            case 5:
                __ctx1__.__varCheckStatus = new CheckStatus();
                if ( !PostProgressInc( __seg__, __ctx__, 6 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 6;
            case 6:
                __ctx1__.__varAdServices = new Tiger.BT.Staff.ADServices.ADService();
                if ( !PostProgressInc( __seg__, __ctx__, 7 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 7;
            case 7:
                if ( !PreProgressInc( __seg__, __ctx__, 8 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[4],__eventData[2],_stateMgrs[1].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 8;
            case 8:
                __ctx2__ = new ____scope34_2(this);
                _stateMgrs[2] = __ctx2__;
                if ( !PostProgressInc( __seg__, __ctx__, 9 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 9;
            case 9:
                __ctx1__.StartContext(__seg__, __ctx2__);
                if ( !PostProgressInc( __seg__, __ctx__, 10 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                return Microsoft.XLANGs.Core.StopConditions.Blocked;
            case 10:
                if ( !PreProgressInc( __seg__, __ctx__, 11 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[12],__eventData[5],_stateMgrs[1].TrackDataStream );
                __ctx2__.Finally();
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 11;
            case 11:
                if ( !PreProgressInc( __seg__, __ctx__, 12 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[3],__eventData[6],_stateMgrs[1].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 12;
            case 12:
                if (!__ctx1__.CleanupAndPrepareToCommit(__seg__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if ( !PostProgressInc( __seg__, __ctx__, 13 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 13;
            case 13:
                if ( !PreProgressInc( __seg__, __ctx__, 14 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                __ctx1__.OnCommit();
                goto case 14;
            case 14:
                __seg__.SegmentDone();
                _segments[0].PredecessorDone(this);
                break;
            }
            return Microsoft.XLANGs.Core.StopConditions.Completed;
        }

        public Microsoft.XLANGs.Core.StopConditions segment2(Microsoft.XLANGs.Core.StopConditions stopOn)
        {
            Microsoft.XLANGs.Core.Segment __seg__ = _segments[2];
            Microsoft.XLANGs.Core.Context __ctx__ = (Microsoft.XLANGs.Core.Context)_stateMgrs[2];
            __ValidateByName_root_0 __ctx0__ = (__ValidateByName_root_0)_stateMgrs[0];
            __ValidateByName_1 __ctx1__ = (__ValidateByName_1)_stateMgrs[1];
            ____scope34_2 __ctx2__ = (____scope34_2)_stateMgrs[2];

            switch (__seg__.Progress)
            {
            case 0:
                __ctx__.PrologueCompleted = true;
                if ( !PostProgressInc( __seg__, __ctx__, 1 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 1;
            case 1:
                if ( !PreProgressInc( __seg__, __ctx__, 2 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[6],__eventData[3],_stateMgrs[2].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 2;
            case 2:
                {
                    Tiger.BT.Staff.ValidatePassword.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus __Msg_CheckStatus_Type = new Tiger.BT.Staff.ValidatePassword.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus("Msg_CheckStatus_Type", __ctx1__);

                    __ctx1__.__varCheckStatus = __ctx1__.__varAdServices.ValidatePasswordByUserName((System.String)__ctx1__.__Msg_ValidateByName_RQ_Type.part.GetDistinguishedField("UserName"), (System.String)__ctx1__.__Msg_ValidateByName_RQ_Type.part.GetDistinguishedField("Password"));
                    if (__ctx1__ != null)
                        __ctx1__.__varAdServices = null;
                    if (__ctx1__ != null && __ctx1__.__Msg_ValidateByName_RQ_Type != null)
                    {
                        __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByName_RQ_Type);
                        __ctx1__.__Msg_ValidateByName_RQ_Type = null;
                    }
                    __Msg_CheckStatus_Type.part.LoadFrom(__ctx1__.__varCheckStatus);
                    if (__ctx1__ != null)
                        __ctx1__.__varCheckStatus = null;

                    if (__ctx1__.__Msg_CheckStatus_Type != null)
                        __ctx1__.UnrefMessage(__ctx1__.__Msg_CheckStatus_Type);
                    __ctx1__.__Msg_CheckStatus_Type = __Msg_CheckStatus_Type;
                    __ctx1__.RefMessage(__ctx1__.__Msg_CheckStatus_Type);
                }
                __ctx1__.__Msg_CheckStatus_Type.ConstructionCompleteEvent(false);
                if ( !PostProgressInc( __seg__, __ctx__, 3 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 3;
            case 3:
                if ( !PreProgressInc( __seg__, __ctx__, 4 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Construct);
                    __edata.Messages.Add(__ctx1__.__Msg_CheckStatus_Type);
                    Tracker.FireEvent(__eventLocations[7],__edata,_stateMgrs[2].TrackDataStream );
                }
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 4;
            case 4:
                if ( !PreProgressInc( __seg__, __ctx__, 5 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[8],__eventData[3],_stateMgrs[2].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 5;
            case 5:
                {
                    __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse __Msg_ValidateByName_RS_Type = new __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse("Msg_ValidateByName_RS_Type", __ctx1__);

                    ApplyTransform(typeof(Tiger.BT.Staff.ValidatePassword.Maps.CheckStatus_ByName), new object[] {__Msg_ValidateByName_RS_Type.part}, new object[] {__ctx1__.__Msg_CheckStatus_Type.part});

                    if (__ctx1__.__Msg_ValidateByName_RS_Type != null)
                        __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByName_RS_Type);
                    __ctx1__.__Msg_ValidateByName_RS_Type = __Msg_ValidateByName_RS_Type;
                    __ctx1__.RefMessage(__ctx1__.__Msg_ValidateByName_RS_Type);
                }
                __ctx1__.__Msg_ValidateByName_RS_Type.ConstructionCompleteEvent(true);
                if ( !PostProgressInc( __seg__, __ctx__, 6 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 6;
            case 6:
                if ( !PreProgressInc( __seg__, __ctx__, 7 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Construct);
                    __edata.Messages.Add(__ctx1__.__Msg_ValidateByName_RS_Type);
                    __edata.Messages.Add(__ctx1__.__Msg_CheckStatus_Type);
                    Tracker.FireEvent(__eventLocations[9],__edata,_stateMgrs[2].TrackDataStream );
                }
                if (__ctx1__ != null && __ctx1__.__Msg_CheckStatus_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_CheckStatus_Type);
                    __ctx1__.__Msg_CheckStatus_Type = null;
                }
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 7;
            case 7:
                if ( !PreProgressInc( __seg__, __ctx__, 8 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[10],__eventData[4],_stateMgrs[2].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 8;
            case 8:
                if (!__ctx2__.PrepareToPendingCommit(__seg__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if ( !PostProgressInc( __seg__, __ctx__, 9 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 9;
            case 9:
                if ( !PreProgressInc( __seg__, __ctx__, 10 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Port_UnlockByName.SendMessage(0, __ctx1__.__Msg_ValidateByName_RS_Type, null, null, __ctx2__, __seg__ , Microsoft.XLANGs.Core.ActivityFlags.NextActivityPersists );
                if (Port_UnlockByName != null)
                {
                    Port_UnlockByName.Close(__ctx2__, __seg__);
                    Port_UnlockByName = null;
                }
                if ((stopOn & Microsoft.XLANGs.Core.StopConditions.OutgoingResp) != 0)
                    return Microsoft.XLANGs.Core.StopConditions.OutgoingResp;
                goto case 10;
            case 10:
                if ( !PreProgressInc( __seg__, __ctx__, 11 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Send);
                    __edata.Messages.Add(__ctx1__.__Msg_ValidateByName_RS_Type);
                    __edata.PortName = @"Port_UnlockByName";
                    Tracker.FireEvent(__eventLocations[11],__edata,_stateMgrs[2].TrackDataStream );
                }
                if (__ctx1__ != null && __ctx1__.__Msg_ValidateByName_RS_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByName_RS_Type);
                    __ctx1__.__Msg_ValidateByName_RS_Type = null;
                }
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 11;
            case 11:
                if (!__ctx2__.CleanupAndPrepareToCommit(__seg__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if ( !PostProgressInc( __seg__, __ctx__, 12 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 12;
            case 12:
                if ( !PreProgressInc( __seg__, __ctx__, 13 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                __ctx2__.OnCommit();
                goto case 13;
            case 13:
                __seg__.SegmentDone();
                _segments[1].PredecessorDone(this);
                break;
            }
            return Microsoft.XLANGs.Core.StopConditions.Completed;
        }
    }
    //#line 182 "C:\Users\omk0029.cyk\Documents\SourceCode\Tiger.BT.Staff.ValidatePassword\BTSolution\Orchestrations\ValidateByStaffID.odx"
    [Microsoft.XLANGs.BaseTypes.StaticSubscriptionAttribute(
        0, "Port_UnlockByStaffID", "ValidateByStaffID", -1, -1, true
    )]
    [Microsoft.XLANGs.BaseTypes.ServicePortsAttribute(
        new Microsoft.XLANGs.BaseTypes.EXLangSParameter[] {
            Microsoft.XLANGs.BaseTypes.EXLangSParameter.ePort|Microsoft.XLANGs.BaseTypes.EXLangSParameter.eImplements
        },
        new System.Type[] {
            typeof(Tiger.BT.Staff.Validate.PortType_ValidateByStaffID)
        },
        new System.String[] {
            "Port_UnlockByStaffID"
        },
        new System.Type[] {
            null
        }
    )]
    [Microsoft.XLANGs.BaseTypes.ServiceCallTreeAttribute(
        new System.Type[] {
        },
        new System.Type[] {
        },
        new System.Type[] {
        }
    )]
    [Microsoft.XLANGs.BaseTypes.ServiceAttribute(
        Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal,
        Microsoft.XLANGs.BaseTypes.EXLangSServiceInfo.eNone
    )]
    [System.SerializableAttribute]
    [Microsoft.XLANGs.BaseTypes.BPELExportableAttribute(false)]
    sealed internal class ValidateByStaffID : Microsoft.BizTalk.XLANGs.BTXEngine.BTXService
    {
        public static readonly Microsoft.XLANGs.BaseTypes.EXLangSAccess __access = Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal;
        public static readonly bool __execable = false;
        [Microsoft.XLANGs.BaseTypes.CallCompensationAttribute(
            Microsoft.XLANGs.BaseTypes.EXLangSCallCompensationInfo.eNone,
            new System.String[] {
            },
            new System.String[] {
            }
        )]
        public static void __bodyProxy()
        {
        }
        private static System.Guid _serviceId = Microsoft.XLANGs.Core.HashHelper.HashServiceType(typeof(ValidateByStaffID));
        private static volatile System.Guid[] _activationSubIds;

        private static new object _lockIdentity = new object();

        public static System.Guid UUID { get { return _serviceId; } }
        public override System.Guid ServiceId { get { return UUID; } }

        protected override System.Guid[] ActivationSubGuids
        {
            get { return _activationSubIds; }
            set { _activationSubIds = value; }
        }

        protected override object StaleStateLock
        {
            get { return _lockIdentity; }
        }

        protected override bool HasActivation { get { return true; } }

        internal bool IsExeced = false;

        static ValidateByStaffID()
        {
            Microsoft.BizTalk.XLANGs.BTXEngine.BTXService.CacheStaticState( _serviceId );
        }

        private void ConstructorHelper()
        {
            _segments = new Microsoft.XLANGs.Core.Segment[] {
                new Microsoft.XLANGs.Core.Segment( new Microsoft.XLANGs.Core.Segment.SegmentCode(this.segment0), 0, 0, 0),
                new Microsoft.XLANGs.Core.Segment( new Microsoft.XLANGs.Core.Segment.SegmentCode(this.segment1), 1, 1, 1),
                new Microsoft.XLANGs.Core.Segment( new Microsoft.XLANGs.Core.Segment.SegmentCode(this.segment2), 1, 2, 2)
            };

            _Locks = 0;
            _rootContext = new __ValidateByStaffID_root_0(this);
            _stateMgrs = new Microsoft.XLANGs.Core.IStateManager[3];
            _stateMgrs[0] = _rootContext;
            FinalConstruct();
        }

        public ValidateByStaffID(System.Guid instanceId, Microsoft.BizTalk.XLANGs.BTXEngine.BTXSession session, Microsoft.BizTalk.XLANGs.BTXEngine.BTXEvents tracker)
            : base(instanceId, session, "ValidateByStaffID", tracker)
        {
            ConstructorHelper();
        }

        public ValidateByStaffID(int callIndex, System.Guid instanceId, Microsoft.BizTalk.XLANGs.BTXEngine.BTXService parent)
            : base(callIndex, instanceId, parent, "ValidateByStaffID")
        {
            ConstructorHelper();
        }

        private const string _symInfo = @"
<XsymFile>
<ProcessFlow xmlns:om='http://schemas.microsoft.com/BizTalk/2003/DesignerData'>      <shapeType>RootShape</shapeType>      <ShapeID>e28edf76-084d-45df-8b17-aa692043e460</ShapeID>      
<children>                          
<ShapeInfo>      <shapeType>ReceiveShape</shapeType>      <ShapeID>1a64d02e-b99f-49a9-909f-d3ed6dfabdfd</ShapeID>      <ParentLink>ServiceBody_Statement</ParentLink>                <shapeText>Receive_UnlockByStaffID_RQ</shapeText>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>ScopeShape</shapeType>      <ShapeID>73ddf4cb-153d-44ed-9410-818f9bc55898</ShapeID>      <ParentLink>ServiceBody_Statement</ParentLink>                <shapeText>Scope_StaffPinReset</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>ConstructShape</shapeType>      <ShapeID>d69b6b8a-bc6b-44f3-9491-f0017bb4c01a</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>ConstructMessage_CheckStatus</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>MessageAssignmentShape</shapeType>      <ShapeID>9c99e570-0f3d-4701-ae7e-6c8eb8facd21</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>MessageAssignment_CheckStatus_Type</shapeText>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>MessageRefShape</shapeType>      <ShapeID>e30bface-6736-4368-b682-5a2408c1a820</ShapeID>      <ParentLink>Construct_MessageRef</ParentLink>                  
<children>                </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>ConstructShape</shapeType>      <ShapeID>90bf927a-fbf5-4689-8188-fd6ead68cd4c</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>ConstructMessage_ValidateByStaffID_RS_Type</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>MessageRefShape</shapeType>      <ShapeID>6b07c41c-7baa-4dd8-b632-a3c89e315d15</ShapeID>      <ParentLink>Construct_MessageRef</ParentLink>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>TransformShape</shapeType>      <ShapeID>04f43242-50a3-42f3-86e5-7a915abdca30</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>Transform_ResetPinRS_To_StaffPinResetRS</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>MessagePartRefShape</shapeType>      <ShapeID>1b923957-b6c6-4ebd-9770-e094e249da10</ShapeID>      <ParentLink>Transform_OutputMessagePartRef</ParentLink>                <shapeText>MessagePartReference_2</shapeText>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>MessagePartRefShape</shapeType>      <ShapeID>48cfdcc2-6b71-4ea1-b979-bec20e3e39c2</ShapeID>      <ParentLink>Transform_InputMessagePartRef</ParentLink>                <shapeText>MessagePartReference_1</shapeText>                  
<children>                </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>SendShape</shapeType>      <ShapeID>c1d62995-1ed5-4be8-a381-82d1e4685e6a</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>Send_ValidateByStaffID_RS</shapeText>                  
<children>                </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                  </children>
  </ProcessFlow><Metadata>

<TrkMetadata>
<ActionName>'ValidateByStaffID'</ActionName><IsAtomic>0</IsAtomic><Line>182</Line><Position>14</Position><ShapeID>'e211a116-cb8b-44e7-a052-0de295aa0001'</ShapeID>
</TrkMetadata>

<TrkMetadata>
<Line>194</Line><Position>22</Position><ShapeID>'1a64d02e-b99f-49a9-909f-d3ed6dfabdfd'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_ValidateByStaffID_RQ_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDRequest</schema><direction>Out</direction></MsgInfo>
</Messages>
</TrkMetadata>

<TrkMetadata>
<ActionName>'??__scope35'</ActionName><IsAtomic>0</IsAtomic><Line>198</Line><Position>13</Position><ShapeID>'73ddf4cb-153d-44ed-9410-818f9bc55898'</ShapeID>
<Messages>
</Messages>
</TrkMetadata>

<TrkMetadata>
<Line>203</Line><Position>21</Position><ShapeID>'d69b6b8a-bc6b-44f3-9491-f0017bb4c01a'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_CheckStatus_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus</schema><direction>Out</direction></MsgInfo>
</Messages>
</TrkMetadata>

<TrkMetadata>
<Line>210</Line><Position>21</Position><ShapeID>'90bf927a-fbf5-4689-8188-fd6ead68cd4c'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_ValidateByStaffID_RS_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse</schema><direction>Out</direction></MsgInfo>
	<MsgInfo><name>Msg_CheckStatus_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus</schema><direction>In</direction></MsgInfo>
</Messages>
</TrkMetadata>

<TrkMetadata>
<Line>216</Line><Position>21</Position><ShapeID>'c1d62995-1ed5-4be8-a381-82d1e4685e6a'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_ValidateByStaffID_RS_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse</schema><direction>Out</direction></MsgInfo>
</Messages>
</TrkMetadata>
</Metadata>
</XsymFile>";

        public override string odXml { get { return _symODXML; } }

        private const string _symODXML = @"
<?xml version='1.0' encoding='utf-8' standalone='yes'?>
<om:MetaModel MajorVersion='1' MinorVersion='3' Core='2b131234-7959-458d-834f-2dc0769ce683' ScheduleModel='66366196-361d-448d-976f-cab5e87496d2' xmlns:om='http://schemas.microsoft.com/BizTalk/2003/DesignerData'>
    <om:Element Type='Module' OID='15d36a3e-1aab-4f93-bba5-bbf28a9223a7' LowerBound='1.1' HigherBound='52.1'>
        <om:Property Name='ReportToAnalyst' Value='True' />
        <om:Property Name='Name' Value='Tiger.BT.Staff.Validate' />
        <om:Property Name='Signal' Value='False' />
        <om:Element Type='PortType' OID='9f9d431b-859d-428f-8387-46c313ed7439' ParentLink='Module_PortType' LowerBound='4.1' HigherBound='11.1'>
            <om:Property Name='Synchronous' Value='True' />
            <om:Property Name='TypeModifier' Value='Internal' />
            <om:Property Name='ReportToAnalyst' Value='True' />
            <om:Property Name='Name' Value='PortType_ValidateByStaffID' />
            <om:Property Name='Signal' Value='True' />
            <om:Element Type='OperationDeclaration' OID='9f07af2e-7e26-4c8e-b5a5-47303441878c' ParentLink='PortType_OperationDeclaration' LowerBound='6.1' HigherBound='10.1'>
                <om:Property Name='OperationType' Value='RequestResponse' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='ValidateByStaffID' />
                <om:Property Name='Signal' Value='True' />
                <om:Element Type='MessageRef' OID='878b3c78-323c-4d3c-8490-9b40bd936cfd' ParentLink='OperationDeclaration_RequestMessageRef' LowerBound='8.13' HigherBound='8.83'>
                    <om:Property Name='Ref' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDRequest' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Request' />
                    <om:Property Name='Signal' Value='True' />
                </om:Element>
                <om:Element Type='MessageRef' OID='50f89466-fc90-4b78-9fe5-73afb75951d6' ParentLink='OperationDeclaration_ResponseMessageRef' LowerBound='8.85' HigherBound='8.156'>
                    <om:Property Name='Ref' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Response' />
                    <om:Property Name='Signal' Value='True' />
                </om:Element>
            </om:Element>
        </om:Element>
        <om:Element Type='ServiceDeclaration' OID='4f9f4fa0-1fc5-4bc6-b291-ceb2ec51c953' ParentLink='Module_ServiceDeclaration' LowerBound='11.1' HigherBound='51.1'>
            <om:Property Name='InitializedTransactionType' Value='False' />
            <om:Property Name='IsInvokable' Value='False' />
            <om:Property Name='TypeModifier' Value='Internal' />
            <om:Property Name='ReportToAnalyst' Value='True' />
            <om:Property Name='Name' Value='ValidateByStaffID' />
            <om:Property Name='Signal' Value='True' />
            <om:Element Type='VariableDeclaration' OID='2dfe7712-41ac-475d-a728-97d95f5666a1' ParentLink='ServiceDeclaration_VariableDeclaration' LowerBound='19.1' HigherBound='20.1'>
                <om:Property Name='UseDefaultConstructor' Value='True' />
                <om:Property Name='Type' Value='CheckStatus' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='varCheckStatus' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='VariableDeclaration' OID='674e8afd-5229-4868-8c23-71cac95c42a9' ParentLink='ServiceDeclaration_VariableDeclaration' LowerBound='20.1' HigherBound='21.1'>
                <om:Property Name='UseDefaultConstructor' Value='True' />
                <om:Property Name='Type' Value='Tiger.BT.Staff.ADServices.ADService' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='varAdServices' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='MessageDeclaration' OID='4722554a-92b7-44bb-9b04-88aa2f3df243' ParentLink='ServiceDeclaration_MessageDeclaration' LowerBound='16.1' HigherBound='17.1'>
                <om:Property Name='Type' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Msg_ValidateByStaffID_RS_Type' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='MessageDeclaration' OID='a29360f1-8823-440b-9cb7-b9ef4b3628d7' ParentLink='ServiceDeclaration_MessageDeclaration' LowerBound='17.1' HigherBound='18.1'>
                <om:Property Name='Type' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDRequest' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Msg_ValidateByStaffID_RQ_Type' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='MessageDeclaration' OID='0446a26d-c049-4e12-8e6c-acf7792315ef' ParentLink='ServiceDeclaration_MessageDeclaration' LowerBound='18.1' HigherBound='19.1'>
                <om:Property Name='Type' Value='Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Msg_CheckStatus_Type' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='ServiceBody' OID='e28edf76-084d-45df-8b17-aa692043e460' ParentLink='ServiceDeclaration_ServiceBody'>
                <om:Property Name='Signal' Value='False' />
                <om:Element Type='Receive' OID='1a64d02e-b99f-49a9-909f-d3ed6dfabdfd' ParentLink='ServiceBody_Statement' LowerBound='23.1' HigherBound='27.1'>
                    <om:Property Name='Activate' Value='True' />
                    <om:Property Name='PortName' Value='Port_UnlockByStaffID' />
                    <om:Property Name='MessageName' Value='Msg_ValidateByStaffID_RQ_Type' />
                    <om:Property Name='OperationName' Value='ValidateByStaffID' />
                    <om:Property Name='OperationMessageName' Value='Request' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Receive_UnlockByStaffID_RQ' />
                    <om:Property Name='Signal' Value='True' />
                </om:Element>
                <om:Element Type='Scope' OID='73ddf4cb-153d-44ed-9410-818f9bc55898' ParentLink='ServiceBody_Statement' LowerBound='27.1' HigherBound='49.1'>
                    <om:Property Name='InitializedTransactionType' Value='True' />
                    <om:Property Name='IsSynchronized' Value='False' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Scope_StaffPinReset' />
                    <om:Property Name='Signal' Value='True' />
                    <om:Element Type='Construct' OID='d69b6b8a-bc6b-44f3-9491-f0017bb4c01a' ParentLink='ComplexStatement_Statement' LowerBound='32.1' HigherBound='39.1'>
                        <om:Property Name='ReportToAnalyst' Value='True' />
                        <om:Property Name='Name' Value='ConstructMessage_CheckStatus' />
                        <om:Property Name='Signal' Value='True' />
                        <om:Element Type='MessageAssignment' OID='9c99e570-0f3d-4701-ae7e-6c8eb8facd21' ParentLink='ComplexStatement_Statement' LowerBound='35.1' HigherBound='38.1'>
                            <om:Property Name='Expression' Value='varCheckStatus = varAdServices.ValidatePasswordByStaffID(Msg_ValidateByStaffID_RQ_Type.EmpolyeeID,Msg_ValidateByStaffID_RQ_Type.Password);&#xD;&#xA;Msg_CheckStatus_Type = varCheckStatus;&#xD;&#xA;' />
                            <om:Property Name='ReportToAnalyst' Value='False' />
                            <om:Property Name='Name' Value='MessageAssignment_CheckStatus_Type' />
                            <om:Property Name='Signal' Value='True' />
                        </om:Element>
                        <om:Element Type='MessageRef' OID='e30bface-6736-4368-b682-5a2408c1a820' ParentLink='Construct_MessageRef' LowerBound='33.31' HigherBound='33.51'>
                            <om:Property Name='Ref' Value='Msg_CheckStatus_Type' />
                            <om:Property Name='ReportToAnalyst' Value='True' />
                            <om:Property Name='Signal' Value='False' />
                        </om:Element>
                    </om:Element>
                    <om:Element Type='Construct' OID='90bf927a-fbf5-4689-8188-fd6ead68cd4c' ParentLink='ComplexStatement_Statement' LowerBound='39.1' HigherBound='45.1'>
                        <om:Property Name='ReportToAnalyst' Value='True' />
                        <om:Property Name='Name' Value='ConstructMessage_ValidateByStaffID_RS_Type' />
                        <om:Property Name='Signal' Value='True' />
                        <om:Element Type='MessageRef' OID='6b07c41c-7baa-4dd8-b632-a3c89e315d15' ParentLink='Construct_MessageRef' LowerBound='40.31' HigherBound='40.60'>
                            <om:Property Name='Ref' Value='Msg_ValidateByStaffID_RS_Type' />
                            <om:Property Name='ReportToAnalyst' Value='True' />
                            <om:Property Name='Signal' Value='False' />
                        </om:Element>
                        <om:Element Type='Transform' OID='04f43242-50a3-42f3-86e5-7a915abdca30' ParentLink='ComplexStatement_Statement' LowerBound='42.1' HigherBound='44.1'>
                            <om:Property Name='ClassName' Value='Tiger.BT.Staff.ValidatePassword.Maps.CheckStatus_ByStaffID' />
                            <om:Property Name='ReportToAnalyst' Value='True' />
                            <om:Property Name='Name' Value='Transform_ResetPinRS_To_StaffPinResetRS' />
                            <om:Property Name='Signal' Value='False' />
                            <om:Element Type='MessagePartRef' OID='1b923957-b6c6-4ebd-9770-e094e249da10' ParentLink='Transform_OutputMessagePartRef' LowerBound='43.36' HigherBound='43.65'>
                                <om:Property Name='MessageRef' Value='Msg_ValidateByStaffID_RS_Type' />
                                <om:Property Name='ReportToAnalyst' Value='True' />
                                <om:Property Name='Name' Value='MessagePartReference_2' />
                                <om:Property Name='Signal' Value='False' />
                            </om:Element>
                            <om:Element Type='MessagePartRef' OID='48cfdcc2-6b71-4ea1-b979-bec20e3e39c2' ParentLink='Transform_InputMessagePartRef' LowerBound='43.129' HigherBound='43.149'>
                                <om:Property Name='MessageRef' Value='Msg_CheckStatus_Type' />
                                <om:Property Name='ReportToAnalyst' Value='True' />
                                <om:Property Name='Name' Value='MessagePartReference_1' />
                                <om:Property Name='Signal' Value='False' />
                            </om:Element>
                        </om:Element>
                    </om:Element>
                    <om:Element Type='Send' OID='c1d62995-1ed5-4be8-a381-82d1e4685e6a' ParentLink='ComplexStatement_Statement' LowerBound='45.1' HigherBound='47.1'>
                        <om:Property Name='PortName' Value='Port_UnlockByStaffID' />
                        <om:Property Name='MessageName' Value='Msg_ValidateByStaffID_RS_Type' />
                        <om:Property Name='OperationName' Value='ValidateByStaffID' />
                        <om:Property Name='OperationMessageName' Value='Response' />
                        <om:Property Name='ReportToAnalyst' Value='True' />
                        <om:Property Name='Name' Value='Send_ValidateByStaffID_RS' />
                        <om:Property Name='Signal' Value='True' />
                    </om:Element>
                </om:Element>
            </om:Element>
            <om:Element Type='PortDeclaration' OID='9ebbc4ae-3c6a-4355-b76c-3a9e28f684be' ParentLink='ServiceDeclaration_PortDeclaration' LowerBound='14.1' HigherBound='16.1'>
                <om:Property Name='PortModifier' Value='Implements' />
                <om:Property Name='Orientation' Value='Left' />
                <om:Property Name='PortIndex' Value='-1' />
                <om:Property Name='IsWebPort' Value='False' />
                <om:Property Name='OrderedDelivery' Value='False' />
                <om:Property Name='DeliveryNotification' Value='None' />
                <om:Property Name='Type' Value='Tiger.BT.Staff.Validate.PortType_ValidateByStaffID' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Port_UnlockByStaffID' />
                <om:Property Name='Signal' Value='True' />
                <om:Element Type='LogicalBindingAttribute' OID='f070c34c-1776-4ac9-bfa0-3c565b354519' ParentLink='PortDeclaration_CLRAttribute' LowerBound='14.1' HigherBound='15.1'>
                    <om:Property Name='Signal' Value='False' />
                </om:Element>
            </om:Element>
        </om:Element>
    </om:Element>
</om:MetaModel>
";

        [System.SerializableAttribute]
        public class __ValidateByStaffID_root_0 : Microsoft.XLANGs.Core.ServiceContext
        {
            public __ValidateByStaffID_root_0(Microsoft.XLANGs.Core.Service svc)
                : base(svc, "ValidateByStaffID")
            {
            }

            public override int Index { get { return 0; } }

            public override Microsoft.XLANGs.Core.Segment InitialSegment
            {
                get { return _service._segments[0]; }
            }
            public override Microsoft.XLANGs.Core.Segment FinalSegment
            {
                get { return _service._segments[0]; }
            }

            public override int CompensationSegment { get { return -1; } }
            public override bool OnError()
            {
                Finally();
                return false;
            }

            public override void Finally()
            {
                ValidateByStaffID __svc__ = (ValidateByStaffID)_service;
                __ValidateByStaffID_root_0 __ctx0__ = (__ValidateByStaffID_root_0)(__svc__._stateMgrs[0]);

                if (__svc__.Port_UnlockByStaffID != null)
                {
                    __svc__.Port_UnlockByStaffID.Close(this, null);
                    __svc__.Port_UnlockByStaffID = null;
                }
                base.Finally();
            }

            internal Microsoft.XLANGs.Core.SubscriptionWrapper __subWrapper0;
        }


        [System.SerializableAttribute]
        public class __ValidateByStaffID_1 : Microsoft.XLANGs.Core.ExceptionHandlingContext
        {
            public __ValidateByStaffID_1(Microsoft.XLANGs.Core.Service svc)
                : base(svc, "ValidateByStaffID")
            {
            }

            public override int Index { get { return 1; } }

            public override bool CombineParentCommit { get { return true; } }

            public override Microsoft.XLANGs.Core.Segment InitialSegment
            {
                get { return _service._segments[1]; }
            }
            public override Microsoft.XLANGs.Core.Segment FinalSegment
            {
                get { return _service._segments[1]; }
            }

            public override int CompensationSegment { get { return -1; } }
            public override bool OnError()
            {
                Finally();
                return false;
            }

            public override void Finally()
            {
                ValidateByStaffID __svc__ = (ValidateByStaffID)_service;
                base.Finally();
            }

            [Microsoft.XLANGs.Core.UserVariableAttribute("Msg_ValidateByStaffID_RS_Type")]
            public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse __Msg_ValidateByStaffID_RS_Type;
            [Microsoft.XLANGs.Core.UserVariableAttribute("Msg_ValidateByStaffID_RQ_Type")]
            public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest __Msg_ValidateByStaffID_RQ_Type;
            [Microsoft.XLANGs.Core.UserVariableAttribute("Msg_CheckStatus_Type")]
            public Tiger.BT.Staff.ValidatePassword.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus __Msg_CheckStatus_Type;
            [Microsoft.XLANGs.Core.UserVariableAttribute("varCheckStatus")]
            internal CheckStatus __varCheckStatus;
            [Microsoft.XLANGs.Core.UserVariableAttribute("varAdServices")]
            internal Tiger.BT.Staff.ADServices.ADService __varAdServices;
        }


        [System.SerializableAttribute]
        public class ____scope35_2 : Microsoft.XLANGs.Core.ExceptionHandlingContext
        {
            public ____scope35_2(Microsoft.XLANGs.Core.Service svc)
                : base(svc, "??__scope35")
            {
            }

            public override int Index { get { return 2; } }

            public override bool CombineParentCommit { get { return true; } }

            public override Microsoft.XLANGs.Core.Segment InitialSegment
            {
                get { return _service._segments[2]; }
            }
            public override Microsoft.XLANGs.Core.Segment FinalSegment
            {
                get { return _service._segments[2]; }
            }

            public override int CompensationSegment { get { return -1; } }
            public override bool OnError()
            {
                Finally();
                return false;
            }

            public override void Finally()
            {
                ValidateByStaffID __svc__ = (ValidateByStaffID)_service;
                __ValidateByStaffID_1 __ctx1__ = (__ValidateByStaffID_1)(__svc__._stateMgrs[1]);

                if (__ctx1__ != null && __ctx1__.__Msg_ValidateByStaffID_RS_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByStaffID_RS_Type);
                    __ctx1__.__Msg_ValidateByStaffID_RS_Type = null;
                }
                if (__ctx1__ != null)
                    __ctx1__.__varAdServices = null;
                if (__ctx1__ != null)
                    __ctx1__.__varCheckStatus = null;
                if (__ctx1__ != null && __ctx1__.__Msg_CheckStatus_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_CheckStatus_Type);
                    __ctx1__.__Msg_CheckStatus_Type = null;
                }
                if (__ctx1__ != null && __ctx1__.__Msg_ValidateByStaffID_RQ_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByStaffID_RQ_Type);
                    __ctx1__.__Msg_ValidateByStaffID_RQ_Type = null;
                }
                base.Finally();
            }

        }

        private static Microsoft.XLANGs.Core.CorrelationType[] _correlationTypes = null;
        public override Microsoft.XLANGs.Core.CorrelationType[] CorrelationTypes { get { return _correlationTypes; } }

        private static System.Guid[] _convoySetIds;

        public override System.Guid[] ConvoySetGuids
        {
            get { return _convoySetIds; }
            set { _convoySetIds = value; }
        }

        public static object[] StaticConvoySetInformation
        {
            get {
                return null;
            }
        }

        [Microsoft.XLANGs.BaseTypes.LogicalBindingAttribute()]
        [Microsoft.XLANGs.BaseTypes.PortAttribute(
            Microsoft.XLANGs.BaseTypes.EXLangSParameter.eImplements
        )]
        [Microsoft.XLANGs.Core.UserVariableAttribute("Port_UnlockByStaffID")]
        internal PortType_ValidateByStaffID Port_UnlockByStaffID;

        public static Microsoft.XLANGs.Core.PortInfo[] _portInfo = new Microsoft.XLANGs.Core.PortInfo[] {
            new Microsoft.XLANGs.Core.PortInfo(new Microsoft.XLANGs.Core.OperationInfo[] {PortType_ValidateByStaffID.ValidateByStaffID},
                                               typeof(ValidateByStaffID).GetField("Port_UnlockByStaffID", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance),
                                               Microsoft.XLANGs.BaseTypes.Polarity.implements,
                                               false,
                                               Microsoft.XLANGs.Core.HashHelper.HashPort(typeof(ValidateByStaffID), "Port_UnlockByStaffID"),
                                               null)
        };

        public override Microsoft.XLANGs.Core.PortInfo[] PortInformation
        {
            get { return _portInfo; }
        }

        static public System.Collections.Hashtable PortsInformation
        {
            get
            {
                System.Collections.Hashtable h = new System.Collections.Hashtable();
                h[_portInfo[0].Name] = _portInfo[0];
                return h;
            }
        }

        public static System.Type[] InvokedServicesTypes
        {
            get
            {
                return new System.Type[] {
                    // type of each service invoked by this service
                };
            }
        }

        public static System.Type[] CalledServicesTypes
        {
            get
            {
                return new System.Type[] {
                };
            }
        }

        public static System.Type[] ExecedServicesTypes
        {
            get
            {
                return new System.Type[] {
                };
            }
        }

        public static object[] StaticSubscriptionsInformation {
            get {
                return new object[1]{
                     new object[5] { _portInfo[0], 0, null , -1, true }
                };
            }
        }

        public static Microsoft.XLANGs.RuntimeTypes.Location[] __eventLocations = new Microsoft.XLANGs.RuntimeTypes.Location[] {
            new Microsoft.XLANGs.RuntimeTypes.Location(0, "00000000-0000-0000-0000-000000000000", 1, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(1, "1a64d02e-b99f-49a9-909f-d3ed6dfabdfd", 1, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(2, "1a64d02e-b99f-49a9-909f-d3ed6dfabdfd", 1, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(3, "00000000-0000-0000-0000-000000000000", 1, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(4, "73ddf4cb-153d-44ed-9410-818f9bc55898", 1, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(5, "00000000-0000-0000-0000-000000000000", 2, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(6, "d69b6b8a-bc6b-44f3-9491-f0017bb4c01a", 2, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(7, "d69b6b8a-bc6b-44f3-9491-f0017bb4c01a", 2, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(8, "90bf927a-fbf5-4689-8188-fd6ead68cd4c", 2, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(9, "90bf927a-fbf5-4689-8188-fd6ead68cd4c", 2, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(10, "c1d62995-1ed5-4be8-a381-82d1e4685e6a", 2, true),
            new Microsoft.XLANGs.RuntimeTypes.Location(11, "c1d62995-1ed5-4be8-a381-82d1e4685e6a", 2, false),
            new Microsoft.XLANGs.RuntimeTypes.Location(12, "73ddf4cb-153d-44ed-9410-818f9bc55898", 1, false)
        };

        public override Microsoft.XLANGs.RuntimeTypes.Location[] EventLocations
        {
            get { return __eventLocations; }
        }

        public static Microsoft.XLANGs.RuntimeTypes.EventData[] __eventData = new Microsoft.XLANGs.RuntimeTypes.EventData[] {
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Body),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Receive),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Scope),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Construct),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.Start | Microsoft.XLANGs.RuntimeTypes.Operation.Send),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Scope),
            new Microsoft.XLANGs.RuntimeTypes.EventData( Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Body)
        };

        public static int[] __progressLocation0 = new int[] { 0,0,0,3,3,};
        public static int[] __progressLocation1 = new int[] { 0,0,1,1,2,2,2,4,4,4,12,3,3,3,3,};
        public static int[] __progressLocation2 = new int[] { 6,6,6,7,8,8,9,10,10,10,11,11,11,11,};

        public static int[][] __progressLocations = new int[3] [] {__progressLocation0,__progressLocation1,__progressLocation2};
        public override int[][] ProgressLocations {get {return __progressLocations;} }

        public Microsoft.XLANGs.Core.StopConditions segment0(Microsoft.XLANGs.Core.StopConditions stopOn)
        {
            Microsoft.XLANGs.Core.Segment __seg__ = _segments[0];
            Microsoft.XLANGs.Core.Context __ctx__ = (Microsoft.XLANGs.Core.Context)_stateMgrs[0];
            __ValidateByStaffID_root_0 __ctx0__ = (__ValidateByStaffID_root_0)_stateMgrs[0];
            __ValidateByStaffID_1 __ctx1__ = (__ValidateByStaffID_1)_stateMgrs[1];

            switch (__seg__.Progress)
            {
            case 0:
                Port_UnlockByStaffID = new PortType_ValidateByStaffID(0, this);
                __ctx__.PrologueCompleted = true;
                __ctx0__.__subWrapper0 = new Microsoft.XLANGs.Core.SubscriptionWrapper(ActivationSubGuids[0], Port_UnlockByStaffID, this);
                if ( !PostProgressInc( __seg__, __ctx__, 1 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                if ((stopOn & Microsoft.XLANGs.Core.StopConditions.Initialized) != 0)
                    return Microsoft.XLANGs.Core.StopConditions.Initialized;
                goto case 1;
            case 1:
                __ctx1__ = new __ValidateByStaffID_1(this);
                _stateMgrs[1] = __ctx1__;
                if ( !PostProgressInc( __seg__, __ctx__, 2 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 2;
            case 2:
                __ctx0__.StartContext(__seg__, __ctx1__);
                if ( !PostProgressInc( __seg__, __ctx__, 3 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                return Microsoft.XLANGs.Core.StopConditions.Blocked;
            case 3:
                if (!__ctx0__.CleanupAndPrepareToCommit(__seg__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if ( !PostProgressInc( __seg__, __ctx__, 4 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 4;
            case 4:
                __ctx1__.Finally();
                ServiceDone(__seg__, (Microsoft.XLANGs.Core.Context)_stateMgrs[0]);
                __ctx0__.OnCommit();
                break;
            }
            return Microsoft.XLANGs.Core.StopConditions.Completed;
        }

        public Microsoft.XLANGs.Core.StopConditions segment1(Microsoft.XLANGs.Core.StopConditions stopOn)
        {
            Microsoft.XLANGs.Core.Envelope __msgEnv__ = null;
            Microsoft.XLANGs.Core.Segment __seg__ = _segments[1];
            Microsoft.XLANGs.Core.Context __ctx__ = (Microsoft.XLANGs.Core.Context)_stateMgrs[1];
            __ValidateByStaffID_root_0 __ctx0__ = (__ValidateByStaffID_root_0)_stateMgrs[0];
            __ValidateByStaffID_1 __ctx1__ = (__ValidateByStaffID_1)_stateMgrs[1];
            ____scope35_2 __ctx2__ = (____scope35_2)_stateMgrs[2];

            switch (__seg__.Progress)
            {
            case 0:
                __ctx1__.__varCheckStatus = default(CheckStatus);
                __ctx1__.__varAdServices = default(Tiger.BT.Staff.ADServices.ADService);
                __ctx__.PrologueCompleted = true;
                if ( !PostProgressInc( __seg__, __ctx__, 1 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 1;
            case 1:
                if ( !PreProgressInc( __seg__, __ctx__, 2 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[0],__eventData[0],_stateMgrs[1].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 2;
            case 2:
                if ( !PreProgressInc( __seg__, __ctx__, 3 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[1],__eventData[1],_stateMgrs[1].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 3;
            case 3:
                if (!Port_UnlockByStaffID.GetMessageId(__ctx0__.__subWrapper0.getSubscription(this), __seg__, __ctx1__, out __msgEnv__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if (__ctx1__.__Msg_ValidateByStaffID_RQ_Type != null)
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByStaffID_RQ_Type);
                __ctx1__.__Msg_ValidateByStaffID_RQ_Type = new __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest("Msg_ValidateByStaffID_RQ_Type", __ctx1__);
                __ctx1__.RefMessage(__ctx1__.__Msg_ValidateByStaffID_RQ_Type);
                Port_UnlockByStaffID.ReceiveMessage(0, __msgEnv__, __ctx1__.__Msg_ValidateByStaffID_RQ_Type, null, (Microsoft.XLANGs.Core.Context)_stateMgrs[1], __seg__);
                if ( !PostProgressInc( __seg__, __ctx__, 4 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 4;
            case 4:
                if ( !PreProgressInc( __seg__, __ctx__, 5 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Receive);
                    __edata.Messages.Add(__ctx1__.__Msg_ValidateByStaffID_RQ_Type);
                    __edata.PortName = @"Port_UnlockByStaffID";
                    Tracker.FireEvent(__eventLocations[2],__edata,_stateMgrs[1].TrackDataStream );
                }
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 5;
            case 5:
                __ctx1__.__varCheckStatus = new CheckStatus();
                if ( !PostProgressInc( __seg__, __ctx__, 6 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 6;
            case 6:
                __ctx1__.__varAdServices = new Tiger.BT.Staff.ADServices.ADService();
                if ( !PostProgressInc( __seg__, __ctx__, 7 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 7;
            case 7:
                if ( !PreProgressInc( __seg__, __ctx__, 8 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[4],__eventData[2],_stateMgrs[1].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 8;
            case 8:
                __ctx2__ = new ____scope35_2(this);
                _stateMgrs[2] = __ctx2__;
                if ( !PostProgressInc( __seg__, __ctx__, 9 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 9;
            case 9:
                __ctx1__.StartContext(__seg__, __ctx2__);
                if ( !PostProgressInc( __seg__, __ctx__, 10 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                return Microsoft.XLANGs.Core.StopConditions.Blocked;
            case 10:
                if ( !PreProgressInc( __seg__, __ctx__, 11 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[12],__eventData[5],_stateMgrs[1].TrackDataStream );
                __ctx2__.Finally();
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 11;
            case 11:
                if ( !PreProgressInc( __seg__, __ctx__, 12 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[3],__eventData[6],_stateMgrs[1].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 12;
            case 12:
                if (!__ctx1__.CleanupAndPrepareToCommit(__seg__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if ( !PostProgressInc( __seg__, __ctx__, 13 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 13;
            case 13:
                if ( !PreProgressInc( __seg__, __ctx__, 14 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                __ctx1__.OnCommit();
                goto case 14;
            case 14:
                __seg__.SegmentDone();
                _segments[0].PredecessorDone(this);
                break;
            }
            return Microsoft.XLANGs.Core.StopConditions.Completed;
        }

        public Microsoft.XLANGs.Core.StopConditions segment2(Microsoft.XLANGs.Core.StopConditions stopOn)
        {
            Microsoft.XLANGs.Core.Segment __seg__ = _segments[2];
            Microsoft.XLANGs.Core.Context __ctx__ = (Microsoft.XLANGs.Core.Context)_stateMgrs[2];
            __ValidateByStaffID_root_0 __ctx0__ = (__ValidateByStaffID_root_0)_stateMgrs[0];
            __ValidateByStaffID_1 __ctx1__ = (__ValidateByStaffID_1)_stateMgrs[1];
            ____scope35_2 __ctx2__ = (____scope35_2)_stateMgrs[2];

            switch (__seg__.Progress)
            {
            case 0:
                __ctx__.PrologueCompleted = true;
                if ( !PostProgressInc( __seg__, __ctx__, 1 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 1;
            case 1:
                if ( !PreProgressInc( __seg__, __ctx__, 2 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[6],__eventData[3],_stateMgrs[2].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 2;
            case 2:
                {
                    Tiger.BT.Staff.ValidatePassword.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus __Msg_CheckStatus_Type = new Tiger.BT.Staff.ValidatePassword.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus("Msg_CheckStatus_Type", __ctx1__);

                    __ctx1__.__varCheckStatus = __ctx1__.__varAdServices.ValidatePasswordByStaffID((System.String)__ctx1__.__Msg_ValidateByStaffID_RQ_Type.part.GetDistinguishedField("EmpolyeeID"), (System.String)__ctx1__.__Msg_ValidateByStaffID_RQ_Type.part.GetDistinguishedField("Password"));
                    if (__ctx1__ != null)
                        __ctx1__.__varAdServices = null;
                    if (__ctx1__ != null && __ctx1__.__Msg_ValidateByStaffID_RQ_Type != null)
                    {
                        __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByStaffID_RQ_Type);
                        __ctx1__.__Msg_ValidateByStaffID_RQ_Type = null;
                    }
                    __Msg_CheckStatus_Type.part.LoadFrom(__ctx1__.__varCheckStatus);
                    if (__ctx1__ != null)
                        __ctx1__.__varCheckStatus = null;

                    if (__ctx1__.__Msg_CheckStatus_Type != null)
                        __ctx1__.UnrefMessage(__ctx1__.__Msg_CheckStatus_Type);
                    __ctx1__.__Msg_CheckStatus_Type = __Msg_CheckStatus_Type;
                    __ctx1__.RefMessage(__ctx1__.__Msg_CheckStatus_Type);
                }
                __ctx1__.__Msg_CheckStatus_Type.ConstructionCompleteEvent(false);
                if ( !PostProgressInc( __seg__, __ctx__, 3 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 3;
            case 3:
                if ( !PreProgressInc( __seg__, __ctx__, 4 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Construct);
                    __edata.Messages.Add(__ctx1__.__Msg_CheckStatus_Type);
                    Tracker.FireEvent(__eventLocations[7],__edata,_stateMgrs[2].TrackDataStream );
                }
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 4;
            case 4:
                if ( !PreProgressInc( __seg__, __ctx__, 5 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[8],__eventData[3],_stateMgrs[2].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 5;
            case 5:
                {
                    __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse __Msg_ValidateByStaffID_RS_Type = new __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse("Msg_ValidateByStaffID_RS_Type", __ctx1__);

                    ApplyTransform(typeof(Tiger.BT.Staff.ValidatePassword.Maps.CheckStatus_ByStaffID), new object[] {__Msg_ValidateByStaffID_RS_Type.part}, new object[] {__ctx1__.__Msg_CheckStatus_Type.part});

                    if (__ctx1__.__Msg_ValidateByStaffID_RS_Type != null)
                        __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByStaffID_RS_Type);
                    __ctx1__.__Msg_ValidateByStaffID_RS_Type = __Msg_ValidateByStaffID_RS_Type;
                    __ctx1__.RefMessage(__ctx1__.__Msg_ValidateByStaffID_RS_Type);
                }
                __ctx1__.__Msg_ValidateByStaffID_RS_Type.ConstructionCompleteEvent(true);
                if ( !PostProgressInc( __seg__, __ctx__, 6 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 6;
            case 6:
                if ( !PreProgressInc( __seg__, __ctx__, 7 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Construct);
                    __edata.Messages.Add(__ctx1__.__Msg_ValidateByStaffID_RS_Type);
                    __edata.Messages.Add(__ctx1__.__Msg_CheckStatus_Type);
                    Tracker.FireEvent(__eventLocations[9],__edata,_stateMgrs[2].TrackDataStream );
                }
                if (__ctx1__ != null && __ctx1__.__Msg_CheckStatus_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_CheckStatus_Type);
                    __ctx1__.__Msg_CheckStatus_Type = null;
                }
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 7;
            case 7:
                if ( !PreProgressInc( __seg__, __ctx__, 8 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Tracker.FireEvent(__eventLocations[10],__eventData[4],_stateMgrs[2].TrackDataStream );
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 8;
            case 8:
                if (!__ctx2__.PrepareToPendingCommit(__seg__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if ( !PostProgressInc( __seg__, __ctx__, 9 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 9;
            case 9:
                if ( !PreProgressInc( __seg__, __ctx__, 10 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                Port_UnlockByStaffID.SendMessage(0, __ctx1__.__Msg_ValidateByStaffID_RS_Type, null, null, __ctx2__, __seg__ , Microsoft.XLANGs.Core.ActivityFlags.NextActivityPersists );
                if (Port_UnlockByStaffID != null)
                {
                    Port_UnlockByStaffID.Close(__ctx2__, __seg__);
                    Port_UnlockByStaffID = null;
                }
                if ((stopOn & Microsoft.XLANGs.Core.StopConditions.OutgoingResp) != 0)
                    return Microsoft.XLANGs.Core.StopConditions.OutgoingResp;
                goto case 10;
            case 10:
                if ( !PreProgressInc( __seg__, __ctx__, 11 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Send);
                    __edata.Messages.Add(__ctx1__.__Msg_ValidateByStaffID_RS_Type);
                    __edata.PortName = @"Port_UnlockByStaffID";
                    Tracker.FireEvent(__eventLocations[11],__edata,_stateMgrs[2].TrackDataStream );
                }
                if (__ctx1__ != null && __ctx1__.__Msg_ValidateByStaffID_RS_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByStaffID_RS_Type);
                    __ctx1__.__Msg_ValidateByStaffID_RS_Type = null;
                }
                if (IsDebugged)
                    return Microsoft.XLANGs.Core.StopConditions.InBreakpoint;
                goto case 11;
            case 11:
                if (!__ctx2__.CleanupAndPrepareToCommit(__seg__))
                    return Microsoft.XLANGs.Core.StopConditions.Blocked;
                if ( !PostProgressInc( __seg__, __ctx__, 12 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 12;
            case 12:
                if ( !PreProgressInc( __seg__, __ctx__, 13 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                __ctx2__.OnCommit();
                goto case 13;
            case 13:
                __seg__.SegmentDone();
                _segments[1].PredecessorDone(this);
                break;
            }
            return Microsoft.XLANGs.Core.StopConditions.Completed;
        }
    }

    [System.SerializableAttribute]
    sealed public class __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest__ : Microsoft.XLANGs.Core.XSDPart
    {
        private static Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameRequest _schema = new Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameRequest();

        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest__(Microsoft.XLANGs.Core.XMessage msg, string name, int index) : base(msg, name, index) { }

        
        #region part reflection support
        public static Microsoft.XLANGs.BaseTypes.SchemaBase PartSchema { get { return (Microsoft.XLANGs.BaseTypes.SchemaBase)_schema; } }
        #endregion // part reflection support
    }

    [Microsoft.XLANGs.BaseTypes.MessageTypeAttribute(
        Microsoft.XLANGs.BaseTypes.EXLangSAccess.ePublic,
        Microsoft.XLANGs.BaseTypes.EXLangSMessageInfo.eThirdKind,
        "Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameRequest",
        new System.Type[]{
            typeof(Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameRequest)
        },
        new string[]{
            "part"
        },
        new System.Type[]{
            typeof(__Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest__)
        },
        0,
        @"http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByNameRequest#ValidateByNameRequest"
    )]
    [System.SerializableAttribute]
    sealed public class __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest : Microsoft.BizTalk.XLANGs.BTXEngine.BTXMessage
    {
        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest__ part;

        private void __CreatePartWrappers()
        {
            part = new __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest__(this, "part", 0);
            this.AddPart("part", 0, part);
        }

        public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameRequest(string msgName, Microsoft.XLANGs.Core.Context ctx) : base(msgName, ctx)
        {
            __CreatePartWrappers();
        }
    }

    [System.SerializableAttribute]
    sealed public class __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse__ : Microsoft.XLANGs.Core.XSDPart
    {
        private static Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameResponse _schema = new Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameResponse();

        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse__(Microsoft.XLANGs.Core.XMessage msg, string name, int index) : base(msg, name, index) { }

        
        #region part reflection support
        public static Microsoft.XLANGs.BaseTypes.SchemaBase PartSchema { get { return (Microsoft.XLANGs.BaseTypes.SchemaBase)_schema; } }
        #endregion // part reflection support
    }

    [Microsoft.XLANGs.BaseTypes.MessageTypeAttribute(
        Microsoft.XLANGs.BaseTypes.EXLangSAccess.ePublic,
        Microsoft.XLANGs.BaseTypes.EXLangSMessageInfo.eThirdKind,
        "Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameResponse",
        new System.Type[]{
            typeof(Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByNameResponse)
        },
        new string[]{
            "part"
        },
        new System.Type[]{
            typeof(__Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse__)
        },
        0,
        @"http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByNameResponse#ValidateByNameResponse"
    )]
    [System.SerializableAttribute]
    sealed public class __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse : Microsoft.BizTalk.XLANGs.BTXEngine.BTXMessage
    {
        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse__ part;

        private void __CreatePartWrappers()
        {
            part = new __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse__(this, "part", 0);
            this.AddPart("part", 0, part);
        }

        public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByNameResponse(string msgName, Microsoft.XLANGs.Core.Context ctx) : base(msgName, ctx)
        {
            __CreatePartWrappers();
        }
    }

    [System.SerializableAttribute]
    sealed public class __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest__ : Microsoft.XLANGs.Core.XSDPart
    {
        private static Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDRequest _schema = new Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDRequest();

        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest__(Microsoft.XLANGs.Core.XMessage msg, string name, int index) : base(msg, name, index) { }

        
        #region part reflection support
        public static Microsoft.XLANGs.BaseTypes.SchemaBase PartSchema { get { return (Microsoft.XLANGs.BaseTypes.SchemaBase)_schema; } }
        #endregion // part reflection support
    }

    [Microsoft.XLANGs.BaseTypes.MessageTypeAttribute(
        Microsoft.XLANGs.BaseTypes.EXLangSAccess.ePublic,
        Microsoft.XLANGs.BaseTypes.EXLangSMessageInfo.eThirdKind,
        "Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDRequest",
        new System.Type[]{
            typeof(Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDRequest)
        },
        new string[]{
            "part"
        },
        new System.Type[]{
            typeof(__Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest__)
        },
        0,
        @"http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDRequest#ValidateByStaffIDRequest"
    )]
    [System.SerializableAttribute]
    sealed public class __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest : Microsoft.BizTalk.XLANGs.BTXEngine.BTXMessage
    {
        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest__ part;

        private void __CreatePartWrappers()
        {
            part = new __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest__(this, "part", 0);
            this.AddPart("part", 0, part);
        }

        public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDRequest(string msgName, Microsoft.XLANGs.Core.Context ctx) : base(msgName, ctx)
        {
            __CreatePartWrappers();
        }
    }

    [System.SerializableAttribute]
    sealed public class __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse__ : Microsoft.XLANGs.Core.XSDPart
    {
        private static Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse _schema = new Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse();

        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse__(Microsoft.XLANGs.Core.XMessage msg, string name, int index) : base(msg, name, index) { }

        
        #region part reflection support
        public static Microsoft.XLANGs.BaseTypes.SchemaBase PartSchema { get { return (Microsoft.XLANGs.BaseTypes.SchemaBase)_schema; } }
        #endregion // part reflection support
    }

    [Microsoft.XLANGs.BaseTypes.MessageTypeAttribute(
        Microsoft.XLANGs.BaseTypes.EXLangSAccess.ePublic,
        Microsoft.XLANGs.BaseTypes.EXLangSMessageInfo.eThirdKind,
        "Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse",
        new System.Type[]{
            typeof(Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse)
        },
        new string[]{
            "part"
        },
        new System.Type[]{
            typeof(__Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse__)
        },
        0,
        @"http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDResponse#ValidateByStaffIDResponse"
    )]
    [System.SerializableAttribute]
    sealed public class __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse : Microsoft.BizTalk.XLANGs.BTXEngine.BTXMessage
    {
        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse__ part;

        private void __CreatePartWrappers()
        {
            part = new __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse__(this, "part", 0);
            this.AddPart("part", 0, part);
        }

        public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByStaffIDResponse(string msgName, Microsoft.XLANGs.Core.Context ctx) : base(msgName, ctx)
        {
            __CreatePartWrappers();
        }
    }

    [Microsoft.XLANGs.BaseTypes.BPELExportableAttribute(false)]
    sealed public class _MODULE_PROXY_ { }
}
