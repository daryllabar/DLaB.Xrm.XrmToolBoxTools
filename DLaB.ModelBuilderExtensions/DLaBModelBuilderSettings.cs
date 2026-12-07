using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;

namespace DLaB.ModelBuilderExtensions
{
    public enum LineEndingStyle
    {
        Default,
        LF,
        CRLF
    }

    public static class LineEndings
    {
        public static void ApplyToFile(string path, LineEndingStyle style)
        {
            if (style == LineEndingStyle.Default)
            {
                return;
            }

            var newline = style == LineEndingStyle.LF ? "\n"
                : style == LineEndingStyle.CRLF ? "\r\n"
                : throw new ArgumentOutOfRangeException(nameof(style));
            var contents = File.ReadAllText(path);
            var normalized = contents.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", newline);
            if (contents != normalized)
            {
                File.WriteAllText(path, normalized);
            }
        }
    }

    /// <summary>
    /// Contains settings not configurable via the EBG UI
    /// </summary>
    public class DLaBModelBuilderFlags
    {
        [JsonPropertyName("messageLogicalFieldName")]
        public string MessageLogicalFieldName { get; set; } = "ActionLogicalName";

        [JsonPropertyName("addPrimaryAttributeConsts")]
        public bool AddPrimaryAttributeConsts { get; set; } = true;

        [JsonPropertyName("attributeConstsClassName")]
        public string AttributeConstsClassName { get; set; } = "Fields";

        [JsonPropertyName("camelCaseOptionSetNames")]
        public bool CamelCaseOptionSetNames { get; set; }

        [JsonPropertyName("invalidStringsForPropertiesNeedingNullableTypes")]
        public List<string> InvalidStringsForPropertiesNeedingNullableTypes { get; set; } = new List<string>
        {
            "?",
            ":",
            "(",
            " const ",
            " class ",
            " enum ",
            " System.Nullable<",
            " System.Linq.IQueryable<",
        };

        [JsonPropertyName("labelTextReplacement")]
        public Dictionary<string, string> LabelTextReplacement { get; set; } = new Dictionary<string, string>
        {
            { "$", string.Empty },
            { "(", string.Empty }
        };

        [JsonPropertyName("enableFileDataType")]
        public bool EnableFileDataType { get; set; } = true;

        [JsonPropertyName("loggingEnabled")]
        public bool LoggingEnabled { get; set; }

        [JsonPropertyName("namingServiceMethodsToUseDefault")]
        public NamingServiceMethods NamingServiceMethodsToUseDefault { get; set; } = NamingServiceMethods.None;

        [JsonPropertyName("orgEntityClassName")]
        public string OrgEntityClassName { get; set; } = "OrganizationOwnedEntity";

        [JsonPropertyName("relationshipConstsClassName")]
        public string RelationshipConstsClassName { get; set; } = "Relationships";

        [JsonPropertyName("serializedMetadataRelativeFilePath")]
        public string SerializedMetadataRelativeFilePath { get; set; } = "metadata.xml";

        /// <summary>
        /// Fix for https://github.com/daryllabar/DLaB.Xrm.XrmToolBoxTools/issues/464
        /// </summary>
        [JsonPropertyName("updateEnumerableEntityProperties")]
        public bool UpdateEnumerableEntityProperties { get; set; } = true;

        [JsonPropertyName("updateFileAttributes")]
        public bool UpdateFileAttributes { get; set; } = true;

        [JsonPropertyName("updateMultiOptionSetAttributes")]
        public bool UpdateMultiOptionSetAttributes { get; set; }

        [JsonPropertyName("userEntityClassName")]
        public string UserEntityClassName { get; set; } = "UserOwnedEntity";
    }

    public class DLaBModelBuilder : DLaBModelBuilderFlags
    {
        [JsonPropertyName("addDebuggerNonUserCode")]
        public bool AddDebuggerNonUserCode { get; set; }

        [JsonPropertyName("addNewFilesToProject")] 
        public bool AddNewFilesToProject { get; set; }

        [JsonPropertyName("addOptionSetMetadataAttribute")]
        public bool AddOptionSetMetadataAttribute { get; set; }

        [JsonPropertyName("adjustCasingForEnumOptions")]
        public bool AdjustCasingForEnumOptions { get; set; }

        [JsonPropertyName("attributeBlacklist")]
        public HashSet<string> AttributeBlacklist { get; set; } = new HashSet<string>();

        [JsonPropertyName("builderSettingsJsonRelativePath")]
        public string BuilderSettingsJsonRelativePath { get; set; }

        [JsonPropertyName("camelCaseClassNames")]
        public bool CamelCaseClassNames { get; set; }

        [JsonPropertyName("camelCaseCustomWords")]
        public List<string> CamelCaseCustomWords { get; set; } = new List<string>();

        [JsonPropertyName("camelCaseMemberNames")]
        public bool CamelCaseMemberNames { get; set; }

        private string _camelCaseNamesDictionaryRelativePath;
        [JsonPropertyName("camelCaseNamesDictionaryRelativePath")]
        public string CamelCaseNamesDictionaryPath
        {
            get => _camelCaseNamesDictionaryRelativePath.RootPath(XrmToolBoxPluginPath);
            set => _camelCaseNamesDictionaryRelativePath = value;
        }

        [JsonPropertyName("cleanupCrmSvcUtilLocalOptionSets")]
        public bool CleanupCrmSvcUtilLocalOptionSets { get; set; }

        [JsonPropertyName("createOneFilePerMessage")]
        public bool CreateOneFilePerMessage { get; set; }

        [JsonPropertyName("createOneFilePerEntity")]
        public bool CreateOneFilePerEntity { get; set; }

        [JsonPropertyName("createOneFilePerOptionSet")]
        public bool CreateOneFilePerOptionSet { get; set; }

        [JsonPropertyName("deleteFilesFromOutputFolders")]
        public bool DeleteFilesFromOutputFolders { get; set; }

        [JsonPropertyName("entityAttributeSpecifiedNames")]
        public Dictionary<string, HashSet<string>> EntityAttributeSpecifiedNames { get; set; } = new Dictionary<string, HashSet<string>>();

        [JsonPropertyName("entitiesFileName")]
        public string EntitiesFileName { get; set; } = "Entities.cs";

        [JsonPropertyName("entityBlacklist")]
        public List<string> EntityBlacklist { get; set; } = new List<string>();

        [JsonPropertyName("entityClassNameOverrides")]
        public Dictionary<string, string> EntityClassNameOverrides { get; set; } = new Dictionary<string, string>();

        [JsonPropertyName("entityRegExBlacklist")]
        public List<string> EntityRegExBlacklist { get; set; } = new List<string>();

        [JsonPropertyName("filePrefixText")]
        public string FilePrefixText { get; set; }

        [JsonPropertyName("lineEnding")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public LineEndingStyle LineEnding { get; set; } = LineEndingStyle.Default;

        [JsonPropertyName("generateAllOptionSetLabelMetadata")]
        public bool GenerateAllOptionSetLabelMetadata { get; set; }

        [JsonPropertyName("generateMessageAttributeNameConsts")]
        public bool GenerateMessageAttributeNameConsts { get; set; }

        [JsonPropertyName("generateAnonymousTypeConstructor")]
        public bool GenerateAnonymousTypeConstructor { get; set; }

        [JsonPropertyName("generateConstructorsSansLogicalName")]
        public bool GenerateConstructorsSansLogicalName { get; set; }

        [JsonPropertyName("generateDateTimeMetadataAttribute")]
        public bool GenerateDateTimeMetadataAttribute { get; set; } = true;

        [JsonPropertyName("generateEntityRelationships")]
        public bool GenerateEntityRelationships { get; set; } = true;

        [JsonPropertyName("generateOptionSetProperties")]
        public bool GenerateOptionSetProperties { get; set; }

        [JsonPropertyName("generateOptionSetMetadataAttribute")]
        public bool GenerateOptionSetMetadataAttribute { get; set; }

        [JsonPropertyName("generateTypesAsInternal")]
        public bool GenerateTypesAsInternal { get; set; }

        [JsonPropertyName("groupLocalOptionSetsByEntity")]
        public bool GroupLocalOptionSetsByEntity { get; set; }

        [JsonPropertyName("groupMessageRequestWithResponse")]
        public bool GroupMessageRequestWithResponse { get; set; } = true;

        [JsonPropertyName("includeCommandLine")]
        public bool IncludeCommandLine { get; set; }

        [JsonPropertyName("invalidCSharpNamePrefix")]
        public string InvalidCSharpNamePrefix { get; set; } = "_";

        [JsonPropertyName("localOptionSetFormat")]
        public string LocalOptionSetFormat { get; set; } = "{0}_{1}";

        [JsonPropertyName("makeAllFieldsEditable")]
        public bool MakeAllFieldsEditable { get; set; }

        [JsonPropertyName("makeReadonlyFieldsEditable")]
        public bool MakeReadonlyFieldsEditable { get; set; }

        [JsonPropertyName("makeReferenceTypesNullable")]
        public bool MakeReferenceTypesNullable { get; set; }

        [JsonPropertyName("makeResponseMessagesEditable")]
        public bool MakeResponseMessagesEditable { get; set; }

        [JsonPropertyName("messageBlacklist")]
        public List<string> MessageBlacklist { get; set; } = new List<string>();

        [JsonPropertyName("messagesFileName")]
        public string MessagesFileName { get; set; } = "Messages.cs";

        [JsonPropertyName("modelBuilderLogLevel")]
        public string ModelBuilderLogLevel { get; set; }

        [JsonPropertyName("obsoleteDeprecated")]
        public bool ObsoleteDeprecated { get; set; }

        [JsonPropertyName("obsoleteTokens")]
        public List<string> ObsoleteTokens { get; set; } = new List<string>();

        [JsonPropertyName("optionSetsFileName")]
        public string OptionSetsFileName { get; set; } = "OptionSet.cs";

        private string _optionSetLanguageCodeOverride;
        [JsonPropertyName("optionSetLanguageCodeOverride")]
        public string OptionSetLanguageCodeOverrideString {
            get => _optionSetLanguageCodeOverride;
            set
            {
                _optionSetLanguageCodeOverride = value;
                OptionSetLanguageCodeOverride = string.IsNullOrWhiteSpace(value)
        
                    ? int.MinValue
                    : int.Parse(value);
            }
        }

        [JsonPropertyName("optionSetNames")]
        public Dictionary<string, string> OptionSetNames { get; set; } = new Dictionary<string, string>();
        [JsonPropertyName("optionNameOverrides")]
        public Dictionary<string, string> OptionNameOverrides { get; set; } = new Dictionary<string, string>();
        [JsonIgnore]
        public int OptionSetLanguageCodeOverride { get; set; }
        [JsonPropertyName("outputRelativeDirectory")]
        public string OutputRelativeDirectory { get; set; }

        [JsonPropertyName("projectNameForEarlyBoundFiles")]
        public string ProjectNameForEarlyBoundFiles { get; set; }

        [JsonPropertyName("propertyEnumMappings")]
        public Dictionary<string, string> PropertyEnumMappings { get; set; } = new Dictionary<string, string>();

        [JsonPropertyName("readSerializedMetadata")]
        public bool ReadSerializedMetadata { get; set; }

        [JsonPropertyName("removeRuntimeVersionComment")]
        public bool RemoveRuntimeVersionComment { get; set; } = true;
        [JsonPropertyName("replaceEnumPropertiesWithOptionSet")]
        public bool ReplaceEnumPropertiesWithOptionSet { get; set; }

        [JsonPropertyName("serializeMetadata")]
        public bool SerializeMetadata { get; set; }

        [JsonPropertyName("suppressAutogeneratedFileHeaderComment")]
        public bool SuppressAutogeneratedFileHeaderComment { get; set; }

        [JsonPropertyName("tokenCapitalizationOverrides")]
        public List<string> TokenCapitalizationOverrides { get; set; } = new List<string>();

        private string _transliterationRelativePath;
        [JsonPropertyName("transliterationRelativePath")]
        public string TransliterationPath
        {
            get => _transliterationRelativePath.RootPath(XrmToolBoxPluginPath);
            set => _transliterationRelativePath = value;
        }


        [JsonPropertyName("useCrmSvcUtilStateEnumNamingConvention")]
        public bool UseCrmSvcUtilStateEnumNamingConvention { get; set; }

        [JsonPropertyName("useDisplayNameForBpfName")]
        public bool UseDisplayNameForBpfName { get; set; }

        [JsonPropertyName("useEnumForStateCodes")]
        public bool UseEnumForStateCodes { get; set; }

        [JsonPropertyName("useLogicalNames")]
        public bool UseLogicalNames { get; set; }

        [JsonPropertyName("validCSharpNameRegEx")]
        public string ValidCSharpNameRegEx { get; set; } = @"[^a-zA-Z0-9_]";

        [JsonPropertyName("waitForAttachedDebugger")]
        public bool WaitForAttachedDebugger { get; set; }

        [JsonPropertyName("xrmToolBoxPluginPath")]
        public string XrmToolBoxPluginPath { get; set; }
    }

    public class DLaBModelBuilderSettings
    {
        [JsonPropertyName("dLaB.ModelBuilder")]
        public DLaBModelBuilder DLaBModelBuilder { get; set; } = new DLaBModelBuilder();
        
        [JsonPropertyName("dLaB.ModelBuilder.Flags")]
        public DLaBModelBuilderFlags DLaBModelBuilderFlags { get; set; }

        #region ModelBuilder Properties
        // ReSharper disable InconsistentNaming

        [JsonPropertyName("emitEntityETC")]
        public bool EmitEntityEtc { get; set; }

        [JsonPropertyName("emitFieldsClasses")]
        public bool EmitFieldsClasses { get; set; }
        
        [JsonPropertyName("entityNamesFilter")]
        public List<string> EntityNamesFilter { get; set; } = new List<string>();

        [JsonPropertyName("emitVirtualAttributes")]
        public bool EmitVirtualAttributes { get; set; }

        [JsonPropertyName("entityTypesFolder")]
        public string EntityTypesFolder { get; set; }

        [JsonPropertyName("generateActions")]
        public bool GenerateActions { get; set; }

        [JsonPropertyName("generateGlobalOptionSets")]
        public bool GenerateGlobalOptionSets { get; set; }

        [JsonPropertyName("messageNamesFilter")]
        public List<string> MessageNamesFilter { get; set; } = new List<string>();

        [JsonPropertyName("messagesTypesFolder")]
        public string MessagesTypesFolder { get; set; }

        [JsonPropertyName("namespace")]
        public string Namespace { get; set; }

        [JsonPropertyName("namingService")]
        public string NamingService { get; set; }

        [JsonPropertyName("optionSetsTypesFolder")]
        public string OptionSetsTypesFolder { get; set; }

        /// <summary>
        /// Pulled from the parameters in the ConfigHelper.Initialize
        /// </summary>
        [JsonPropertyName("outDirectory")]
        public string OutDirectory { get; set; }

        [JsonPropertyName("serviceContextName")]
        public string ServiceContextName { get; set; }

        [JsonPropertyName("suppressGeneratedCodeAttribute")]
        public bool SuppressGeneratedCodeAttribute { get; set; }

        [JsonPropertyName("suppressINotifyPattern")]
        public bool SuppressINotifyPattern { get; set; }

        // ReSharper restore InconsistentNaming
        #endregion ModelBuilder Properties

        /// <summary>
        /// Since the EBG will override the dLaB.ModelBuilder setting, we need to process any flag values here.
        /// </summary>
        public void ProcessCustomFlags()
        {
            if (DLaBModelBuilderFlags == null)
            {
                return;
            }

            var customType = DLaBModelBuilderFlags.GetType();
            var properties = customType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            foreach (var property in properties)
            {
                if (!property.CanRead || !property.CanWrite)
                {
                    continue;
                }

                var customValue = property.GetValue(DLaBModelBuilderFlags);
                
                // Skip null values
                if (customValue == null)
                {
                    continue;
                }

                // For collection types, check if they have items
                if (customValue is System.Collections.ICollection collection && collection.Count == 0)
                {
                    continue;
                }

                // For string types, check if they're not empty
                if (customValue is string str && string.IsNullOrEmpty(str))
                {
                    continue;
                }

                // Copy non-null value to DLaBModelBuilder
                property.SetValue(DLaBModelBuilder, customValue);
            }
        }
    }
}
