namespace Tiger.BT.Staff.ValidatePassword.Maps {
    
    
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus", typeof(global::Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse", typeof(global::Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse))]
    public sealed class CheckStatus_ByStaffID : global::Microsoft.XLANGs.BaseTypes.TransformBase {
        
        private const string _strMap = @"<?xml version=""1.0"" encoding=""UTF-16""?>
<xsl:stylesheet xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"" xmlns:msxsl=""urn:schemas-microsoft-com:xslt"" xmlns:var=""http://schemas.microsoft.com/BizTalk/2003/var"" exclude-result-prefixes=""msxsl var s0 userCSharp"" version=""1.0"" xmlns:s0=""http://Tiger.BT.Staff.Schemas.ADServices.CheckStatus"" xmlns:ns0=""http://Tiger.BT.Staff.UpdatePassword.Schemas.Staff.UpdatePasswordByStaffIDResponse"" xmlns:userCSharp=""http://schemas.microsoft.com/BizTalk/2003/userCSharp"">
  <xsl:output omit-xml-declaration=""yes"" method=""xml"" version=""1.0"" />
  <xsl:template match=""/"">
    <xsl:apply-templates select=""/s0:CheckStatus"" />
  </xsl:template>
  <xsl:template match=""/s0:CheckStatus"">
    <xsl:variable name=""var:v2"" select=""userCSharp:LogicalEq(string(ValidationStatus/text()) , &quot;false&quot;)"" />
    <ns0:ValidateByStaffIDResponse>
      <xsl:if test=""ValidationStatus/text()='true'"">
        <xsl:variable name=""var:v1"" select=""&quot;Success&quot;"" />
        <Response>
          <xsl:value-of select=""$var:v1"" />
        </Response>
      </xsl:if>
      <xsl:if test=""string($var:v2)='true'"">
        <xsl:variable name=""var:v3"" select=""&quot;Failure&quot;"" />
        <Response>
          <xsl:value-of select=""$var:v3"" />
        </Response>
      </xsl:if>
      <xsl:if test=""ErrorText"">
        <ErrorText>
          <xsl:value-of select=""ErrorText/text()"" />
        </ErrorText>
      </xsl:if>
      <xsl:if test=""ErrorCode"">
        <ErrorCode>
          <xsl:value-of select=""ErrorCode/text()"" />
        </ErrorCode>
      </xsl:if>
    </ns0:ValidateByStaffIDResponse>
  </xsl:template>
  <msxsl:script language=""C#"" implements-prefix=""userCSharp""><![CDATA[
public bool LogicalEq(string val1, string val2)
{
	bool ret = false;
	double d1 = 0;
	double d2 = 0;
	if (IsNumeric(val1, ref d1) && IsNumeric(val2, ref d2))
	{
		ret = d1 == d2;
	}
	else
	{
		ret = String.Compare(val1, val2, StringComparison.Ordinal) == 0;
	}
	return ret;
}


public bool IsNumeric(string val)
{
	if (val == null)
	{
		return false;
	}
	double d = 0;
	return Double.TryParse(val, System.Globalization.NumberStyles.AllowThousands | System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d);
}

public bool IsNumeric(string val, ref double d)
{
	if (val == null)
	{
		return false;
	}
	return Double.TryParse(val, System.Globalization.NumberStyles.AllowThousands | System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d);
}


]]></msxsl:script>
</xsl:stylesheet>";
        
        private const string _strArgList = @"<ExtensionObjects />";
        
        private const string _strSrcSchemasList0 = @"Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus";
        
        private const global::Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus _srcSchemaTypeReference0 = null;
        
        private const string _strTrgSchemasList0 = @"Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse";
        
        private const global::Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse _trgSchemaTypeReference0 = null;
        
        public override string XmlContent {
            get {
                return _strMap;
            }
        }
        
        public override string XsltArgumentListContent {
            get {
                return _strArgList;
            }
        }
        
        public override string[] SourceSchemas {
            get {
                string[] _SrcSchemas = new string [1];
                _SrcSchemas[0] = @"Tiger.BT.Staff.ValidatePassword.Schemas.ADServices.CheckStatus";
                return _SrcSchemas;
            }
        }
        
        public override string[] TargetSchemas {
            get {
                string[] _TrgSchemas = new string [1];
                _TrgSchemas[0] = @"Tiger.BT.Staff.ValidatePassword.Schemas.Staff.ValidateByStaffIDResponse";
                return _TrgSchemas;
            }
        }
    }
}
