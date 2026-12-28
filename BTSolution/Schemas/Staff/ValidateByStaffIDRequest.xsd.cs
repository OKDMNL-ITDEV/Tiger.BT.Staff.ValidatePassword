namespace Tiger.BT.Staff.ValidatePassword.Schemas.Staff {
    using Microsoft.XLANGs.BaseTypes;
    
    
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.BizTalk.Schema.Compiler", "3.0.1.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    [SchemaType(SchemaTypeEnum.Document)]
    [Schema(@"http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDRequest",@"ValidateByStaffIDRequest")]
    [Microsoft.XLANGs.BaseTypes.DistinguishedFieldAttribute(typeof(System.String), "EmpolyeeID", XPath = @"/*[local-name()='ValidateByStaffIDRequest' and namespace-uri()='http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDRequest']/*[local-name()='EmpolyeeID' and namespace-uri()='']", XsdType = @"string")]
    [Microsoft.XLANGs.BaseTypes.DistinguishedFieldAttribute(typeof(System.String), "Password", XPath = @"/*[local-name()='ValidateByStaffIDRequest' and namespace-uri()='http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDRequest']/*[local-name()='Password' and namespace-uri()='']", XsdType = @"string")]
    [System.SerializableAttribute()]
    [SchemaRoots(new string[] {@"ValidateByStaffIDRequest"})]
    public sealed class ValidateByStaffIDRequest : Microsoft.XLANGs.BaseTypes.SchemaBase {
        
        [System.NonSerializedAttribute()]
        private static object _rawSchema;
        
        [System.NonSerializedAttribute()]
        private const string _strSchema = @"<?xml version=""1.0"" encoding=""utf-16""?>
<xs:schema xmlns=""http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDRequest"" xmlns:b=""http://schemas.microsoft.com/BizTalk/2003"" targetNamespace=""http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDRequest"" xmlns:xs=""http://www.w3.org/2001/XMLSchema"">
  <xs:element name=""ValidateByStaffIDRequest"">
    <xs:annotation>
      <xs:appinfo>
        <b:properties>
          <b:property distinguished=""true"" xpath=""/*[local-name()='ValidateByStaffIDRequest' and namespace-uri()='http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDRequest']/*[local-name()='EmpolyeeID' and namespace-uri()='']"" />
          <b:property distinguished=""true"" xpath=""/*[local-name()='ValidateByStaffIDRequest' and namespace-uri()='http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDRequest']/*[local-name()='Password' and namespace-uri()='']"" />
        </b:properties>
      </xs:appinfo>
    </xs:annotation>
    <xs:complexType>
      <xs:sequence>
        <xs:element minOccurs=""0"" name=""ToSystem"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""MessageId"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""FromSystem"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""EmpolyeeID"" type=""xs:string"" />
        <xs:element minOccurs=""0"" name=""Password"" type=""xs:string"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
</xs:schema>";
        
        public ValidateByStaffIDRequest() {
        }
        
        public override string XmlContent {
            get {
                return _strSchema;
            }
        }
        
        public override string[] RootNodes {
            get {
                string[] _RootElements = new string [1];
                _RootElements[0] = "ValidateByStaffIDRequest";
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
