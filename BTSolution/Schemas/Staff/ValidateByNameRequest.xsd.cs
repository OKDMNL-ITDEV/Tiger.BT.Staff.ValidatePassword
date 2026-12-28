namespace Tiger.BT.Staff.ValidatePassword.Schemas.Staff {
    using Microsoft.XLANGs.BaseTypes;
    
    
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.BizTalk.Schema.Compiler", "3.0.1.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    [SchemaType(SchemaTypeEnum.Document)]
    [Schema(@"http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByNameRequest",@"ValidateByNameRequest")]
    [Microsoft.XLANGs.BaseTypes.DistinguishedFieldAttribute(typeof(System.String), "UserName", XPath = @"/*[local-name()='ValidateByNameRequest' and namespace-uri()='http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByNameRequest']/*[local-name()='UserName' and namespace-uri()='']", XsdType = @"string")]
    [Microsoft.XLANGs.BaseTypes.DistinguishedFieldAttribute(typeof(System.String), "Password", XPath = @"/*[local-name()='ValidateByNameRequest' and namespace-uri()='http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByNameRequest']/*[local-name()='Password' and namespace-uri()='']", XsdType = @"string")]
    [System.SerializableAttribute()]
    [SchemaRoots(new string[] {@"ValidateByNameRequest"})]
    public sealed class ValidateByNameRequest : Microsoft.XLANGs.BaseTypes.SchemaBase {
        
        [System.NonSerializedAttribute()]
        private static object _rawSchema;
        
        [System.NonSerializedAttribute()]
        private const string _strSchema = @"<?xml version=""1.0"" encoding=""utf-16""?>
<xs:schema xmlns=""http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByNameRequest"" xmlns:b=""http://schemas.microsoft.com/BizTalk/2003"" targetNamespace=""http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByNameRequest"" xmlns:xs=""http://www.w3.org/2001/XMLSchema"">
  <xs:element name=""ValidateByNameRequest"">
    <xs:annotation>
      <xs:appinfo>
        <b:properties>
          <b:property distinguished=""true"" xpath=""/*[local-name()='ValidateByNameRequest' and namespace-uri()='http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByNameRequest']/*[local-name()='UserName' and namespace-uri()='']"" />
          <b:property distinguished=""true"" xpath=""/*[local-name()='ValidateByNameRequest' and namespace-uri()='http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByNameRequest']/*[local-name()='Password' and namespace-uri()='']"" />
        </b:properties>
      </xs:appinfo>
    </xs:annotation>
    <xs:complexType>
      <xs:sequence>
        <xs:element minOccurs=""0"" name=""ToSystem"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""MessageId"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""FromSystem"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""UserName"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""Password"" type=""xs:string"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
</xs:schema>";
        
        public ValidateByNameRequest() {
        }
        
        public override string XmlContent {
            get {
                return _strSchema;
            }
        }
        
        public override string[] RootNodes {
            get {
                string[] _RootElements = new string [1];
                _RootElements[0] = "ValidateByNameRequest";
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
