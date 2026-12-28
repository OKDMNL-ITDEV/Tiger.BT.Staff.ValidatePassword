namespace Tiger.BT.Staff.ValidatePassword.Schemas.ADServices {
    using Microsoft.XLANGs.BaseTypes;
    
    
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.BizTalk.Schema.Compiler", "3.0.1.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    [SchemaType(SchemaTypeEnum.Document)]
    [Schema(@"http://Tiger.BT.Staff.Schemas.ADServices.CheckStatus",@"CheckStatus")]
    [System.SerializableAttribute()]
    [SchemaRoots(new string[] {@"CheckStatus"})]
    public sealed class CheckStatus : Microsoft.XLANGs.BaseTypes.SchemaBase {
        
        [System.NonSerializedAttribute()]
        private static object _rawSchema;
        
        [System.NonSerializedAttribute()]
        private const string _strSchema = @"<?xml version=""1.0"" encoding=""utf-16""?>
<xs:schema xmlns=""http://Tiger.BT.Staff.Schemas.ADServices.CheckStatus"" xmlns:b=""http://schemas.microsoft.com/BizTalk/2003"" targetNamespace=""http://Tiger.BT.Staff.Schemas.ADServices.CheckStatus"" xmlns:xs=""http://www.w3.org/2001/XMLSchema"">
  <xs:element name=""CheckStatus"">
    <xs:complexType>
      <xs:sequence>
        <xs:element minOccurs=""0"" name=""ToSystem"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""MessageId"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""FromSystem"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""ValidationStatus"" type=""xs:boolean"" />
        <xs:element minOccurs=""0"" name=""ErrorText"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""ErrorCode"" type=""xs:string"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
</xs:schema>";
        
        public CheckStatus() {
        }
        
        public override string XmlContent {
            get {
                return _strSchema;
            }
        }
        
        public override string[] RootNodes {
            get {
                string[] _RootElements = new string [1];
                _RootElements[0] = "CheckStatus";
                return _RootElements;
            }
        }
        
        protected override object RawSchema {
            get {
                return _rawSchema;
            }
            set {
                _rawSchema = value;
            }
        }
    }
}
