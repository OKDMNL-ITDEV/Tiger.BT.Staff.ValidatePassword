
#pragma warning disable 162

namespace Tiger.BT.Staff.ValidatePassword
{

    [Microsoft.XLANGs.BaseTypes.PortTypeOperationAttribute(
        "ValidateByCardUID",
        new System.Type[]{
            typeof(Tiger.BT.Staff.ValidatePassword.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest), 
            typeof(Tiger.BT.Staff.ValidatePassword.__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse)
        },
        new string[]{
        }
    )]
    [Microsoft.XLANGs.BaseTypes.PortTypeAttribute(Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal, "")]
    [System.SerializableAttribute]
    sealed internal class PortType_ValidateByCardUID : Microsoft.BizTalk.XLANGs.BTXEngine.BTXPortBase
    {
        public PortType_ValidateByCardUID(int portInfo, Microsoft.XLANGs.Core.IServiceProxy s)
            : base(portInfo, s)
        { }
        public PortType_ValidateByCardUID(PortType_ValidateByCardUID p)
            : base(p)
        { }

        public override Microsoft.XLANGs.Core.PortBase Clone()
        {
            PortType_ValidateByCardUID p = new PortType_ValidateByCardUID(this);
            return p;
        }

        public static readonly Microsoft.XLANGs.BaseTypes.EXLangSAccess __access = Microsoft.XLANGs.BaseTypes.EXLangSAccess.eInternal;
        #region port reflection support
        static public Microsoft.XLANGs.Core.OperationInfo ValidateByCardUID = new Microsoft.XLANGs.Core.OperationInfo
        (
            "ValidateByCardUID",
            System.Web.Services.Description.OperationFlow.RequestResponse,
            typeof(PortType_ValidateByCardUID),
            typeof(__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest),
            typeof(__messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse),
            new System.Type[]{},
            new string[]{}
        );
        static public System.Collections.Hashtable OperationsInformation
        {
            get
            {
                System.Collections.Hashtable h = new System.Collections.Hashtable();
                h[ "ValidateByCardUID" ] = ValidateByCardUID;
                return h;
            }
        }
        #endregion // port reflection support
    }
    //#line 182 "C:\Users\omk0029.cyk\Documents\SourceCode\Tiger.BT.Staff.ValidatePassword\BTSolution\Orchestrations\ValidateByCardUID.odx"
    [Microsoft.XLANGs.BaseTypes.StaticSubscriptionAttribute(
        0, "Port_UnlockByName", "ValidateByCardUID", -1, -1, true
    )]
    [Microsoft.XLANGs.BaseTypes.ServicePortsAttribute(
        new Microsoft.XLANGs.BaseTypes.EXLangSParameter[] {
            Microsoft.XLANGs.BaseTypes.EXLangSParameter.ePort|Microsoft.XLANGs.BaseTypes.EXLangSParameter.eImplements
        },
        new System.Type[] {
            typeof(Tiger.BT.Staff.ValidatePassword.PortType_ValidateByCardUID)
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
    sealed internal class ValidateByCardUID : Microsoft.BizTalk.XLANGs.BTXEngine.BTXService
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
        private static System.Guid _serviceId = Microsoft.XLANGs.Core.HashHelper.HashServiceType(typeof(ValidateByCardUID));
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

        static ValidateByCardUID()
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
            _rootContext = new __ValidateByCardUID_root_0(this);
            _stateMgrs = new Microsoft.XLANGs.Core.IStateManager[3];
            _stateMgrs[0] = _rootContext;
            FinalConstruct();
        }

        public ValidateByCardUID(System.Guid instanceId, Microsoft.BizTalk.XLANGs.BTXEngine.BTXSession session, Microsoft.BizTalk.XLANGs.BTXEngine.BTXEvents tracker)
            : base(instanceId, session, "ValidateByCardUID", tracker)
        {
            ConstructorHelper();
        }

        public ValidateByCardUID(int callIndex, System.Guid instanceId, Microsoft.BizTalk.XLANGs.BTXEngine.BTXService parent)
            : base(callIndex, instanceId, parent, "ValidateByCardUID")
        {
            ConstructorHelper();
        }

        private const string _symInfo = @"
<XsymFile>
<ProcessFlow xmlns:om='http://schemas.microsoft.com/BizTalk/2003/DesignerData'>      <shapeType>RootShape</shapeType>      <ShapeID>e28edf76-084d-45df-8b17-aa692043e460</ShapeID>      
<children>                          
<ShapeInfo>      <shapeType>ReceiveShape</shapeType>      <ShapeID>1a64d02e-b99f-49a9-909f-d3ed6dfabdfd</ShapeID>      <ParentLink>ServiceBody_Statement</ParentLink>                <shapeText>Receive_ValidateByName_RQ</shapeText>                  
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
                            
<ShapeInfo>      <shapeType>ConstructShape</shapeType>      <ShapeID>90bf927a-fbf5-4689-8188-fd6ead68cd4c</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>ConstructMessage_ValidateByCardUID_RS_Type</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>MessageRefShape</shapeType>      <ShapeID>6b07c41c-7baa-4dd8-b632-a3c89e315d15</ShapeID>      <ParentLink>Construct_MessageRef</ParentLink>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>TransformShape</shapeType>      <ShapeID>04f43242-50a3-42f3-86e5-7a915abdca30</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>Transform_ResetPinRS_To_StaffPinResetRS</shapeText>                  
<children>                          
<ShapeInfo>      <shapeType>MessagePartRefShape</shapeType>      <ShapeID>78adf70c-171b-429e-ac3d-f75eaa83e7e0</ShapeID>      <ParentLink>Transform_OutputMessagePartRef</ParentLink>                <shapeText>MessagePartReference_2</shapeText>                  
<children>                </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>MessagePartRefShape</shapeType>      <ShapeID>7958da02-e1b0-49a4-be07-6b5644e1873f</ShapeID>      <ParentLink>Transform_InputMessagePartRef</ParentLink>                <shapeText>MessagePartReference_1</shapeText>                  
<children>                </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                            
<ShapeInfo>      <shapeType>SendShape</shapeType>      <ShapeID>c1d62995-1ed5-4be8-a381-82d1e4685e6a</ShapeID>      <ParentLink>ComplexStatement_Statement</ParentLink>                <shapeText>Send_ValidateByName_RS</shapeText>                  
<children>                </children>
  </ShapeInfo>
                  </children>
  </ShapeInfo>
                  </children>
  </ProcessFlow><Metadata>

<TrkMetadata>
<ActionName>'ValidateByCardUID'</ActionName><IsAtomic>0</IsAtomic><Line>182</Line><Position>14</Position><ShapeID>'e211a116-cb8b-44e7-a052-0de295aa0001'</ShapeID>
</TrkMetadata>

<TrkMetadata>
<Line>194</Line><Position>22</Position><ShapeID>'1a64d02e-b99f-49a9-909f-d3ed6dfabdfd'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_ValidateByCardUID_RQ_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDRequest</schema><direction>Out</direction></MsgInfo>
</Messages>
</TrkMetadata>

<TrkMetadata>
<ActionName>'??__scope33'</ActionName><IsAtomic>0</IsAtomic><Line>198</Line><Position>13</Position><ShapeID>'73ddf4cb-153d-44ed-9410-818f9bc55898'</ShapeID>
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
	<MsgInfo><name>Msg_ValidateByCardUID_RS_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDResponse</schema><direction>Out</direction></MsgInfo>
	<MsgInfo><name>Msg_CheckStatus_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus</schema><direction>In</direction></MsgInfo>
</Messages>
</TrkMetadata>

<TrkMetadata>
<Line>216</Line><Position>21</Position><ShapeID>'c1d62995-1ed5-4be8-a381-82d1e4685e6a'</ShapeID>
<Messages>
	<MsgInfo><name>Msg_ValidateByCardUID_RS_Type</name><part>part</part><schema>Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDResponse</schema><direction>Out</direction></MsgInfo>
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
        <om:Property Name='Name' Value='Tiger.BT.Staff.ValidatePassword' />
        <om:Property Name='Signal' Value='False' />
        <om:Element Type='PortType' OID='9f9d431b-859d-428f-8387-46c313ed7439' ParentLink='Module_PortType' LowerBound='4.1' HigherBound='11.1'>
            <om:Property Name='Synchronous' Value='True' />
            <om:Property Name='TypeModifier' Value='Internal' />
            <om:Property Name='ReportToAnalyst' Value='True' />
            <om:Property Name='Name' Value='PortType_ValidateByCardUID' />
            <om:Property Name='Signal' Value='True' />
            <om:Element Type='OperationDeclaration' OID='9f07af2e-7e26-4c8e-b5a5-47303441878c' ParentLink='PortType_OperationDeclaration' LowerBound='6.1' HigherBound='10.1'>
                <om:Property Name='OperationType' Value='RequestResponse' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='ValidateByCardUID' />
                <om:Property Name='Signal' Value='True' />
                <om:Element Type='MessageRef' OID='878b3c78-323c-4d3c-8490-9b40bd936cfd' ParentLink='OperationDeclaration_RequestMessageRef' LowerBound='8.13' HigherBound='8.51'>
                    <om:Property Name='Ref' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDRequest' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Request' />
                    <om:Property Name='Signal' Value='True' />
                </om:Element>
                <om:Element Type='MessageRef' OID='50f89466-fc90-4b78-9fe5-73afb75951d6' ParentLink='OperationDeclaration_ResponseMessageRef' LowerBound='8.53' HigherBound='8.92'>
                    <om:Property Name='Ref' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDResponse' />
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
            <om:Property Name='Name' Value='ValidateByCardUID' />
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
                <om:Property Name='Type' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDResponse' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Msg_ValidateByCardUID_RS_Type' />
                <om:Property Name='Signal' Value='True' />
            </om:Element>
            <om:Element Type='MessageDeclaration' OID='a29360f1-8823-440b-9cb7-b9ef4b3628d7' ParentLink='ServiceDeclaration_MessageDeclaration' LowerBound='17.1' HigherBound='18.1'>
                <om:Property Name='Type' Value='Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDRequest' />
                <om:Property Name='ParamDirection' Value='In' />
                <om:Property Name='ReportToAnalyst' Value='True' />
                <om:Property Name='Name' Value='Msg_ValidateByCardUID_RQ_Type' />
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
                    <om:Property Name='MessageName' Value='Msg_ValidateByCardUID_RQ_Type' />
                    <om:Property Name='OperationName' Value='ValidateByCardUID' />
                    <om:Property Name='OperationMessageName' Value='Request' />
                    <om:Property Name='ReportToAnalyst' Value='True' />
                    <om:Property Name='Name' Value='Receive_ValidateByName_RQ' />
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
                            <om:Property Name='Expression' Value='varCheckStatus = varAdServices.ValidatePasswordByCardUID(Msg_ValidateByCardUID_RQ_Type.CardUID,Msg_ValidateByCardUID_RQ_Type.Password);&#xD;&#xA;Msg_CheckStatus_Type = varCheckStatus;&#xD;&#xA;' />
                            <om:Property Name='ReportToAnalyst' Value='False' />
                            <om:Property Name='Name' Value='MessageAssignment_CheckStatus_Type' />
                            <om:Property Name='Signal' Value='False' />
                        </om:Element>
                        <om:Element Type='MessageRef' OID='e30bface-6736-4368-b682-5a2408c1a820' ParentLink='Construct_MessageRef' LowerBound='33.31' HigherBound='33.51'>
                            <om:Property Name='Ref' Value='Msg_CheckStatus_Type' />
                            <om:Property Name='ReportToAnalyst' Value='True' />
                            <om:Property Name='Signal' Value='False' />
                        </om:Element>
                    </om:Element>
                    <om:Element Type='Construct' OID='90bf927a-fbf5-4689-8188-fd6ead68cd4c' ParentLink='ComplexStatement_Statement' LowerBound='39.1' HigherBound='45.1'>
                        <om:Property Name='ReportToAnalyst' Value='True' />
                        <om:Property Name='Name' Value='ConstructMessage_ValidateByCardUID_RS_Type' />
                        <om:Property Name='Signal' Value='True' />
                        <om:Element Type='MessageRef' OID='6b07c41c-7baa-4dd8-b632-a3c89e315d15' ParentLink='Construct_MessageRef' LowerBound='40.31' HigherBound='40.60'>
                            <om:Property Name='Ref' Value='Msg_ValidateByCardUID_RS_Type' />
                            <om:Property Name='ReportToAnalyst' Value='True' />
                            <om:Property Name='Signal' Value='False' />
                        </om:Element>
                        <om:Element Type='Transform' OID='04f43242-50a3-42f3-86e5-7a915abdca30' ParentLink='ComplexStatement_Statement' LowerBound='42.1' HigherBound='44.1'>
                            <om:Property Name='ClassName' Value='Tiger.BT.Staff.ValidatePassword.Maps.CheckStatus_ByCardUID' />
                            <om:Property Name='ReportToAnalyst' Value='True' />
                            <om:Property Name='Name' Value='Transform_ResetPinRS_To_StaffPinResetRS' />
                            <om:Property Name='Signal' Value='False' />
                            <om:Element Type='MessagePartRef' OID='78adf70c-171b-429e-ac3d-f75eaa83e7e0' ParentLink='Transform_OutputMessagePartRef' LowerBound='43.36' HigherBound='43.65'>
                                <om:Property Name='MessageRef' Value='Msg_ValidateByCardUID_RS_Type' />
                                <om:Property Name='ReportToAnalyst' Value='True' />
                                <om:Property Name='Name' Value='MessagePartReference_2' />
                                <om:Property Name='Signal' Value='False' />
                            </om:Element>
                            <om:Element Type='MessagePartRef' OID='7958da02-e1b0-49a4-be07-6b5644e1873f' ParentLink='Transform_InputMessagePartRef' LowerBound='43.129' HigherBound='43.149'>
                                <om:Property Name='MessageRef' Value='Msg_CheckStatus_Type' />
                                <om:Property Name='ReportToAnalyst' Value='True' />
                                <om:Property Name='Name' Value='MessagePartReference_1' />
                                <om:Property Name='Signal' Value='False' />
                            </om:Element>
                        </om:Element>
                    </om:Element>
                    <om:Element Type='Send' OID='c1d62995-1ed5-4be8-a381-82d1e4685e6a' ParentLink='ComplexStatement_Statement' LowerBound='45.1' HigherBound='47.1'>
                        <om:Property Name='PortName' Value='Port_UnlockByName' />
                        <om:Property Name='MessageName' Value='Msg_ValidateByCardUID_RS_Type' />
                        <om:Property Name='OperationName' Value='ValidateByCardUID' />
                        <om:Property Name='OperationMessageName' Value='Response' />
                        <om:Property Name='ReportToAnalyst' Value='True' />
                        <om:Property Name='Name' Value='Send_ValidateByName_RS' />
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
                <om:Property Name='Type' Value='Tiger.BT.Staff.ValidatePassword.PortType_ValidateByCardUID' />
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
        public class __ValidateByCardUID_root_0 : Microsoft.XLANGs.Core.ServiceContext
        {
            public __ValidateByCardUID_root_0(Microsoft.XLANGs.Core.Service svc)
                : base(svc, "ValidateByCardUID")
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
                ValidateByCardUID __svc__ = (ValidateByCardUID)_service;
                __ValidateByCardUID_root_0 __ctx0__ = (__ValidateByCardUID_root_0)(__svc__._stateMgrs[0]);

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
        public class __ValidateByCardUID_1 : Microsoft.XLANGs.Core.ExceptionHandlingContext
        {
            public __ValidateByCardUID_1(Microsoft.XLANGs.Core.Service svc)
                : base(svc, "ValidateByCardUID")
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
                ValidateByCardUID __svc__ = (ValidateByCardUID)_service;
                base.Finally();
            }

            [Microsoft.XLANGs.Core.UserVariableAttribute("Msg_ValidateByCardUID_RS_Type")]
            public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse __Msg_ValidateByCardUID_RS_Type;
            [Microsoft.XLANGs.Core.UserVariableAttribute("Msg_ValidateByCardUID_RQ_Type")]
            public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest __Msg_ValidateByCardUID_RQ_Type;
            [Microsoft.XLANGs.Core.UserVariableAttribute("Msg_CheckStatus_Type")]
            public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus __Msg_CheckStatus_Type;
            [Microsoft.XLANGs.Core.UserVariableAttribute("varCheckStatus")]
            internal CheckStatus __varCheckStatus;
            [Microsoft.XLANGs.Core.UserVariableAttribute("varAdServices")]
            internal Tiger.BT.Staff.ADServices.ADService __varAdServices;
        }


        [System.SerializableAttribute]
        public class ____scope33_2 : Microsoft.XLANGs.Core.ExceptionHandlingContext
        {
            public ____scope33_2(Microsoft.XLANGs.Core.Service svc)
                : base(svc, "??__scope33")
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
                ValidateByCardUID __svc__ = (ValidateByCardUID)_service;
                __ValidateByCardUID_1 __ctx1__ = (__ValidateByCardUID_1)(__svc__._stateMgrs[1]);

                if (__ctx1__ != null && __ctx1__.__Msg_ValidateByCardUID_RQ_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByCardUID_RQ_Type);
                    __ctx1__.__Msg_ValidateByCardUID_RQ_Type = null;
                }
                if (__ctx1__ != null && __ctx1__.__Msg_ValidateByCardUID_RS_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByCardUID_RS_Type);
                    __ctx1__.__Msg_ValidateByCardUID_RS_Type = null;
                }
                if (__ctx1__ != null)
                    __ctx1__.__varCheckStatus = null;
                if (__ctx1__ != null)
                    __ctx1__.__varAdServices = null;
                if (__ctx1__ != null && __ctx1__.__Msg_CheckStatus_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_CheckStatus_Type);
                    __ctx1__.__Msg_CheckStatus_Type = null;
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
        [Microsoft.XLANGs.Core.UserVariableAttribute("Port_UnlockByName")]
        internal PortType_ValidateByCardUID Port_UnlockByName;

        public static Microsoft.XLANGs.Core.PortInfo[] _portInfo = new Microsoft.XLANGs.Core.PortInfo[] {
            new Microsoft.XLANGs.Core.PortInfo(new Microsoft.XLANGs.Core.OperationInfo[] {PortType_ValidateByCardUID.ValidateByCardUID},
                                               typeof(ValidateByCardUID).GetField("Port_UnlockByName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance),
                                               Microsoft.XLANGs.BaseTypes.Polarity.implements,
                                               false,
                                               Microsoft.XLANGs.Core.HashHelper.HashPort(typeof(ValidateByCardUID), "Port_UnlockByName"),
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
            __ValidateByCardUID_root_0 __ctx0__ = (__ValidateByCardUID_root_0)_stateMgrs[0];
            __ValidateByCardUID_1 __ctx1__ = (__ValidateByCardUID_1)_stateMgrs[1];

            switch (__seg__.Progress)
            {
            case 0:
                Port_UnlockByName = new PortType_ValidateByCardUID(0, this);
                __ctx__.PrologueCompleted = true;
                __ctx0__.__subWrapper0 = new Microsoft.XLANGs.Core.SubscriptionWrapper(ActivationSubGuids[0], Port_UnlockByName, this);
                if ( !PostProgressInc( __seg__, __ctx__, 1 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                if ((stopOn & Microsoft.XLANGs.Core.StopConditions.Initialized) != 0)
                    return Microsoft.XLANGs.Core.StopConditions.Initialized;
                goto case 1;
            case 1:
                __ctx1__ = new __ValidateByCardUID_1(this);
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
            __ValidateByCardUID_root_0 __ctx0__ = (__ValidateByCardUID_root_0)_stateMgrs[0];
            __ValidateByCardUID_1 __ctx1__ = (__ValidateByCardUID_1)_stateMgrs[1];
            ____scope33_2 __ctx2__ = (____scope33_2)_stateMgrs[2];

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
                if (__ctx1__.__Msg_ValidateByCardUID_RQ_Type != null)
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByCardUID_RQ_Type);
                __ctx1__.__Msg_ValidateByCardUID_RQ_Type = new __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest("Msg_ValidateByCardUID_RQ_Type", __ctx1__);
                __ctx1__.RefMessage(__ctx1__.__Msg_ValidateByCardUID_RQ_Type);
                Port_UnlockByName.ReceiveMessage(0, __msgEnv__, __ctx1__.__Msg_ValidateByCardUID_RQ_Type, null, (Microsoft.XLANGs.Core.Context)_stateMgrs[1], __seg__);
                if ( !PostProgressInc( __seg__, __ctx__, 4 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 4;
            case 4:
                if ( !PreProgressInc( __seg__, __ctx__, 5 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Receive);
                    __edata.Messages.Add(__ctx1__.__Msg_ValidateByCardUID_RQ_Type);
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
                __ctx2__ = new ____scope33_2(this);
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
            __ValidateByCardUID_root_0 __ctx0__ = (__ValidateByCardUID_root_0)_stateMgrs[0];
            __ValidateByCardUID_1 __ctx1__ = (__ValidateByCardUID_1)_stateMgrs[1];
            ____scope33_2 __ctx2__ = (____scope33_2)_stateMgrs[2];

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
                    __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus __Msg_CheckStatus_Type = new __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus("Msg_CheckStatus_Type", __ctx1__);

                    __ctx1__.__varCheckStatus = __ctx1__.__varAdServices.ValidatePasswordByCardUID((System.String)__ctx1__.__Msg_ValidateByCardUID_RQ_Type.part.GetDistinguishedField("CardUID"), (System.String)__ctx1__.__Msg_ValidateByCardUID_RQ_Type.part.GetDistinguishedField("Password"));
                    if (__ctx1__ != null)
                        __ctx1__.__varAdServices = null;
                    if (__ctx1__ != null && __ctx1__.__Msg_ValidateByCardUID_RQ_Type != null)
                    {
                        __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByCardUID_RQ_Type);
                        __ctx1__.__Msg_ValidateByCardUID_RQ_Type = null;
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
                    __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse __Msg_ValidateByCardUID_RS_Type = new __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse("Msg_ValidateByCardUID_RS_Type", __ctx1__);

                    ApplyTransform(typeof(Tiger.BT.Staff.ValidatePassword.Maps.CheckStatus_ByCardUID), new object[] {__Msg_ValidateByCardUID_RS_Type.part}, new object[] {__ctx1__.__Msg_CheckStatus_Type.part});

                    if (__ctx1__.__Msg_ValidateByCardUID_RS_Type != null)
                        __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByCardUID_RS_Type);
                    __ctx1__.__Msg_ValidateByCardUID_RS_Type = __Msg_ValidateByCardUID_RS_Type;
                    __ctx1__.RefMessage(__ctx1__.__Msg_ValidateByCardUID_RS_Type);
                }
                __ctx1__.__Msg_ValidateByCardUID_RS_Type.ConstructionCompleteEvent(true);
                if ( !PostProgressInc( __seg__, __ctx__, 6 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                goto case 6;
            case 6:
                if ( !PreProgressInc( __seg__, __ctx__, 7 ) )
                    return Microsoft.XLANGs.Core.StopConditions.Paused;
                {
                    Microsoft.XLANGs.RuntimeTypes.EventData __edata = new Microsoft.XLANGs.RuntimeTypes.EventData(Microsoft.XLANGs.RuntimeTypes.Operation.End | Microsoft.XLANGs.RuntimeTypes.Operation.Construct);
                    __edata.Messages.Add(__ctx1__.__Msg_ValidateByCardUID_RS_Type);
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
                Port_UnlockByName.SendMessage(0, __ctx1__.__Msg_ValidateByCardUID_RS_Type, null, null, __ctx2__, __seg__ , Microsoft.XLANGs.Core.ActivityFlags.NextActivityPersists );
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
                    __edata.Messages.Add(__ctx1__.__Msg_ValidateByCardUID_RS_Type);
                    __edata.PortName = @"Port_UnlockByName";
                    Tracker.FireEvent(__eventLocations[11],__edata,_stateMgrs[2].TrackDataStream );
                }
                if (__ctx1__ != null && __ctx1__.__Msg_ValidateByCardUID_RS_Type != null)
                {
                    __ctx1__.UnrefMessage(__ctx1__.__Msg_ValidateByCardUID_RS_Type);
                    __ctx1__.__Msg_ValidateByCardUID_RS_Type = null;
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
    sealed public class __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest__ : Microsoft.XLANGs.Core.XSDPart
    {
        private static Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDRequest _schema = new Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDRequest();

        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest__(Microsoft.XLANGs.Core.XMessage msg, string name, int index) : base(msg, name, index) { }

        
        #region part reflection support
        public static Microsoft.XLANGs.BaseTypes.SchemaBase PartSchema { get { return (Microsoft.XLANGs.BaseTypes.SchemaBase)_schema; } }
        #endregion // part reflection support
    }

    [Microsoft.XLANGs.BaseTypes.MessageTypeAttribute(
        Microsoft.XLANGs.BaseTypes.EXLangSAccess.ePublic,
        Microsoft.XLANGs.BaseTypes.EXLangSMessageInfo.eThirdKind,
        "Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDRequest",
        new System.Type[]{
            typeof(Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDRequest)
        },
        new string[]{
            "part"
        },
        new System.Type[]{
            typeof(__Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest__)
        },
        0,
        @"http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDRequest#ValidateByCardUIDRequest"
    )]
    [System.SerializableAttribute]
    sealed public class __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest : Microsoft.BizTalk.XLANGs.BTXEngine.BTXMessage
    {
        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest__ part;

        private void __CreatePartWrappers()
        {
            part = new __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest__(this, "part", 0);
            this.AddPart("part", 0, part);
        }

        public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDRequest(string msgName, Microsoft.XLANGs.Core.Context ctx) : base(msgName, ctx)
        {
            __CreatePartWrappers();
        }
    }

    [System.SerializableAttribute]
    sealed public class __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse__ : Microsoft.XLANGs.Core.XSDPart
    {
        private static Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDResponse _schema = new Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDResponse();

        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse__(Microsoft.XLANGs.Core.XMessage msg, string name, int index) : base(msg, name, index) { }

        
        #region part reflection support
        public static Microsoft.XLANGs.BaseTypes.SchemaBase PartSchema { get { return (Microsoft.XLANGs.BaseTypes.SchemaBase)_schema; } }
        #endregion // part reflection support
    }

    [Microsoft.XLANGs.BaseTypes.MessageTypeAttribute(
        Microsoft.XLANGs.BaseTypes.EXLangSAccess.ePublic,
        Microsoft.XLANGs.BaseTypes.EXLangSMessageInfo.eThirdKind,
        "Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDResponse",
        new System.Type[]{
            typeof(Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByCardUIDResponse)
        },
        new string[]{
            "part"
        },
        new System.Type[]{
            typeof(__Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse__)
        },
        0,
        @"http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDResponse#ValidateByCardUIDResponse"
    )]
    [System.SerializableAttribute]
    sealed public class __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse : Microsoft.BizTalk.XLANGs.BTXEngine.BTXMessage
    {
        public __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse__ part;

        private void __CreatePartWrappers()
        {
            part = new __Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse__(this, "part", 0);
            this.AddPart("part", 0, part);
        }

        public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_Staff_ValidateByCardUIDResponse(string msgName, Microsoft.XLANGs.Core.Context ctx) : base(msgName, ctx)
        {
            __CreatePartWrappers();
        }
    }

    [System.SerializableAttribute]
    sealed public class __Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus__ : Microsoft.XLANGs.Core.XSDPart
    {
        private static Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus _schema = new Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus();

        public __Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus__(Microsoft.XLANGs.Core.XMessage msg, string name, int index) : base(msg, name, index) { }

        
        #region part reflection support
        public static Microsoft.XLANGs.BaseTypes.SchemaBase PartSchema { get { return (Microsoft.XLANGs.BaseTypes.SchemaBase)_schema; } }
        #endregion // part reflection support
    }

    [Microsoft.XLANGs.BaseTypes.MessageTypeAttribute(
        Microsoft.XLANGs.BaseTypes.EXLangSAccess.ePublic,
        Microsoft.XLANGs.BaseTypes.EXLangSMessageInfo.eThirdKind,
        "Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus",
        new System.Type[]{
            typeof(Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus)
        },
        new string[]{
            "part"
        },
        new System.Type[]{
            typeof(__Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus__)
        },
        0,
        @"http://Tiger.BT.Staff.Schemas.ADServices.CheckStatus#CheckStatus"
    )]
    [System.SerializableAttribute]
    sealed public class __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus : Microsoft.BizTalk.XLANGs.BTXEngine.BTXMessage
    {
        public __Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus__ part;

        private void __CreatePartWrappers()
        {
            part = new __Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus__(this, "part", 0);
            this.AddPart("part", 0, part);
        }

        public __messagetype_Tiger_BT_Staff_ValidatePassword_Schemas_ADServices_CheckStatus(string msgName, Microsoft.XLANGs.Core.Context ctx) : base(msgName, ctx)
        {
            __CreatePartWrappers();
        }
    }

    [Microsoft.XLANGs.BaseTypes.BPELExportableAttribute(false)]
    sealed public class _MODULE_PROXY_ { }
}
