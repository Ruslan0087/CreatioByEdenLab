define("EdlPrintFormSettings_PreconfiguredPage", /**SCHEMA_DEPS*/[
	"@expertus",
	"css!EdlPrintFormSettings_PreconfiguredPage_Css"
]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "PageTitle",
				"values": {
					"caption": "#MacrosTemplateString(#ResourceString(PageTitle_caption)#)#",
					"visible": true
				}
			},
			{
				"operation": "remove",
				"name": "SetRecordRightsButton"
			},
			{
				"operation": "remove",
				"name": "TagSelect"
			},
			{
				"operation": "merge",
				"name": "TopAreaProfileContainer",
				"values": {
					"columns": [
						"minmax(64px, 1fr)"
					],
					"visible": true,
					"alignItems": "stretch",
					"classes": [
						"edl-print-form-settings"
					]
				}
			},
			{
				"operation": "insert",
				"name": "GeneralPageHintLabelFlexContainer",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch",
					"justifyContent": "start",
					"gap": "small",
					"wrap": "wrap"
				},
				"parentName": "CardToolsContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GeneralPageHintLabel",
				"values": {
					"type": "crt.Label",
					"caption": "#MacrosTemplateString(#ResourceString(GeneralPageHintLabel_caption)#)#",
					"labelType": "headline-2",
					"labelThickness": "default",
					"labelEllipsis": false,
					"labelColor": "auto",
					"labelBackgroundColor": "transparent",
					"labelTextAlign": "start",
					"visible": true
				},
				"parentName": "GeneralPageHintLabelFlexContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FileExtensionComboBox",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PageParameters_FileExtension",
					"labelPosition": "auto",
					"control": "$PageParameters_FileExtension",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"layoutConfig": {},
					"visible": true,
					"readonly": "$IsFileExtensionComboBoxDisabled",
					"placeholder": "",
					"tooltip": "",
					"valueDetails": null
				},
				"parentName": "CardToggleContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ServiceContractExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ServiceContractExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsServiceContractExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ServiceContractGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "ServiceContractExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowContractServiceStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowContractServiceStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowContractServiceStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowContractServiceStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowContractServiceSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowContractServiceSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowContractServiceSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowContractServiceSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowContractServiceDate",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowContractServiceDate",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowContractServiceDate_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowContractServiceDateVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ShowContractServicePeriod",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowContractServicePeriod",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowContractServicePeriod_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowContractServicePeriodVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "ShowContractServiceDuration",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowContractServiceDuration",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowContractServiceDuration_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowContractServiceDurationVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "UseContractServicePiecesUnit",
				"values": {
					"type": "crt.Checkbox",
					"control": "$UseContractServicePiecesUnit",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(UseContractServicePiecesUnit_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsUseContractServicePiecesUnitVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "ShowContractServiceEffect",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowContractServiceEffect",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowContractServiceEffect_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowContractServiceEffectVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "ServiceContractPaymentFromActSigningDate",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ServiceContractPaymentFromActSigningDate",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ServiceContractPaymentFromActSigningDate_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsServiceContractPaymentFromActSigningDateVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "ContractServiceStateClassifierComboBox",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PageParameters_ContractServiceStateClassifier",
					"isAddAllowed": true,
					"control": "$PageParameters_ContractServiceStateClassifier",
					"showValueAsLink": true,
					"labelPosition": null,
					"controlActions": null,
					"listActions": null,
					"tooltip": null,
					"visible": null,
					"readonly": false,
					"placeholder": null,
					"mode": "List",
					"valueDetails": null,
					"isSimpleLookup": null,
					"secondaryDisplayValue": null,
					"layoutConfig": {
						"column": 3,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "ContractServiceAccountTaxForm",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PageParameters_ContractServiceAccountTaxForm",
					"isAddAllowed": true,
					"control": "$PageParameters_ContractServiceAccountTaxForm",
					"showValueAsLink": true,
					"labelPosition": "above",
					"controlActions": [],
					"listActions": [],
					"tooltip": "",
					"visible": "$IsPageParameters_ContractServiceAccountTaxFormVisible",
					"readonly": false,
					"placeholder": "",
					"mode": "List",
					"valueDetails": null,
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "ServiceContractGridContainer",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "InvoiceFopExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(InvoiceFopExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsInvoiceFopExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "InvoiceFopGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "InvoiceFopExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UseInvoiceFopPiecesUnit",
				"values": {
					"type": "crt.Checkbox",
					"control": "$UseInvoiceFopPiecesUnit",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(UseInvoiceFopPiecesUnit_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsUseInvoiceFopPiecesUnitVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "InvoiceFopGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowInvoiceFopStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowInvoiceFopStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowInvoiceFopStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowInvoiceFopStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "InvoiceFopGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowInvoiceFopSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowInvoiceFopSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowInvoiceFopSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowInvoiceFopSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "InvoiceFopGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "InvoiceLlcExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(InvoiceLlcExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsInvoiceLlcExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "InvoiceLlcGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "InvoiceLlcExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowInvoiceLlcSignature",
				"values": {
					"type": "crt.Checkbox",
					"label": "#ResourceString(ShowInvoiceLlcSignature_label)#",
					"labelPosition": "right",
					"control": "$ShowInvoiceLlcSignature",
					"visible": "$IsShowInvoiceLlcSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "InvoiceLlcGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowInvoiceLlcStamp",
				"values": {
					"type": "crt.Checkbox",
					"label": "#ResourceString(ShowInvoiceLlcStamp_label)#",
					"labelPosition": "right",
					"control": "$ShowInvoiceLlcStamp",
					"visible": "$IsShowInvoiceLlcStampVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "InvoiceLlcGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowInvoiceLlcDuration",
				"values": {
					"type": "crt.Checkbox",
					"label": "#ResourceString(ShowInvoiceLlcDuration_label)#",
					"labelPosition": "right",
					"control": "$ShowInvoiceLlcDuration",
					"visible": "$IsShowInvoiceLlcDurationVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "InvoiceLlcGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "AcceptanceActFopExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(AcceptanceActFopExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsAcceptanceActFopExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "AcceptanceActFopGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "AcceptanceActFopExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowAcceptanceActFopStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowAcceptanceActFopStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowAcceptanceActFopStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowAcceptanceActFopStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "AcceptanceActFopGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowAcceptanceActFopSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowAcceptanceActFopSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowAcceptanceActFopSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowAcceptanceActFopSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "AcceptanceActFopGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowAcceptanceActFopDate",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowAcceptanceActFopDate",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowAcceptanceActFopDate_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowAcceptanceActFopDateVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "AcceptanceActFopGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ShowAcceptanceActFopPeriod",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowAcceptanceActFopPeriod",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowAcceptanceActFopPeriod_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowAcceptanceActFopPeriodVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "AcceptanceActFopGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "ShowAcceptanceActFopDuration",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowAcceptanceActFopDuration",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowAcceptanceActFopDuration_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowAcceptanceActFopDurationVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "AcceptanceActFopGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "UseAcceptanceActFopUnit",
				"values": {
					"type": "crt.Checkbox",
					"control": "$UseAcceptanceActFopUnit",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(UseAcceptanceActFopUnit_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsUseAcceptanceActFopUnitVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "AcceptanceActFopGridContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "PeriodicalsPurchaseContractPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(PeriodicalsPurchaseContractPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsPeriodicalsPurchaseContractPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "PeriodicalsPurchaseContractGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "PeriodicalsPurchaseContractPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractStartDate",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractStartDate",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractStartDate_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractStartDateVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractPress",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractPress",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractPress_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractPressVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractNewspapers",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractNewspapers",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractNewspapers_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractNewspapersVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractPeriodicals",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractPeriodicals",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractPeriodicals_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractPeriodicalsVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractMagazines",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractMagazines",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractMagazines_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractMagazinesVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractInterval",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractInterval",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractInterval_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractIntervalVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractPeriod",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractPeriod",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractPeriod_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractPeriodVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractEndDate",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractEndDate",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractEndDate_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractEndDateVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractSignature",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractSignatureVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 3,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "ShowPeriodicalsPurchaseContractStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowPeriodicalsPurchaseContractStamp",
					"label": "#ResourceString(ShowPeriodicalsPurchaseContractStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowPeriodicalsPurchaseContractStampVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "PeriodicalsPurchaseContractGridContainer",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "SeminarsOfflineExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 6,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(SeminarsOfflineExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsSeminarsOfflineExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "SeminarsOfflineGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "SeminarsOfflineExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowSeminarsOfflineStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSeminarsOfflineStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSeminarsOfflineStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSeminarsOfflineStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowSeminarsOfflineSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSeminarsOfflineSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSeminarsOfflineSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSeminarsOfflineSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowSeminarsOfflineEffect",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSeminarsOfflineEffect",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSeminarsOfflineEffect_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSeminarsOfflineEffectVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "SeminarsOfflineStateClassifier",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PageParameters_SeminarsOfflineStateClassifier",
					"labelPosition": "above",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": "$IsPageParameters_SeminarsOfflineStateClassifierVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"control": "$PageParameters_SeminarsOfflineStateClassifier",
					"valueDetails": null,
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "SeminarsOfflineContractDate",
				"values": {
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"control": "$PageParameters_SeminarsOfflineContractDate",
					"label": "$Resources.Strings.PageParameters_SeminarsOfflineContractDate",
					"placeholder": "",
					"readonly": false,
					"labelPosition": "above",
					"tooltip": "",
					"visible": "$IsPageParameters_SeminarsOfflineContractDateVisible",
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "SeminarsOnlineExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(SeminarsOnlineExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsSeminarsOnlineExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "SeminarsOnlineGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "SeminarsOnlineExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowSeminarsOnlineStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSeminarsOnlineStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSeminarsOnlineStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSeminarsOnlineStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOnlineGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowSeminarsOnlineSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSeminarsOnlineSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSeminarsOnlineSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSeminarsOnlineSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOnlineGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowSeminarsOnlineEffect",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSeminarsOnlineEffect",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSeminarsOnlineEffect_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSeminarsOnlineEffectVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOnlineGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "SeminarsOnlineStateClassifier",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PageParameters_SeminarsOnlineStateClassifier",
					"labelPosition": "above",
					"control": "$PageParameters_SeminarsOnlineStateClassifier",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": "$IsPageParameters_SeminarsOnlineStateClassifierVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"valueDetails": null,
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOnlineGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "SeminarsOnlineContractDate",
				"values": {
					"type": "crt.DateTimePicker",
					"label": "$Resources.Strings.PageParameters_SeminarsOnlineContractDate",
					"labelPosition": "above",
					"control": "$PageParameters_SeminarsOnlineContractDate",
					"pickerType": "date",
					"visible": "$IsPageParameters_SeminarsOnlineContractDateVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOnlineGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "SeminarsOfflineUkraineExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(SeminarsOfflineUkraineExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsSeminarsOfflineUkraineExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "SeminarsOfflineUkraineGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "SeminarsOfflineUkraineExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowSeminarsOfflineUkraineStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSeminarsOfflineUkraineStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSeminarsOfflineUkraineStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSeminarsOfflineUkraineStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineUkraineGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowSeminarsOfflineUkraineSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSeminarsOfflineUkraineSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSeminarsOfflineUkraineSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSeminarsOfflineUkraineSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineUkraineGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowSeminarsOfflineUkraineEffect",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSeminarsOfflineUkraineEffect",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSeminarsOfflineUkraineEffect_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSeminarsOfflineUkraineEffectVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineUkraineGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "SeminarsOfflineUkraineStateClassifier",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PageParameters_SeminarsOfflineUkraineStateClassifier",
					"labelPosition": "above",
					"control": "$PageParameters_SeminarsOfflineUkraineStateClassifier",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": "$IsPageParameters_SeminarsOfflineUkraineStateClassifierVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"valueDetails": null,
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineUkraineGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "SeminarsOfflineUkraineContractDate",
				"values": {
					"type": "crt.DateTimePicker",
					"label": "$Resources.Strings.PageParameters_SeminarsOfflineUkraineContractDate",
					"labelPosition": "above",
					"control": "$PageParameters_SeminarsOfflineUkraineContractDate",
					"pickerType": "date",
					"visible": "$IsPageParameters_SeminarsOfflineUkraineContractDateVisible",
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SeminarsOfflineUkraineGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "SchoolSeminarAgreementExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"colSpan": 1,
						"rowSpan": 1,
						"row": 9
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(SchoolSeminarAgreementExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsSchoolSeminarAgreementExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "SchoolSeminarAgreementGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "SchoolSeminarAgreementExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowSchoolSeminarStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSchoolSeminarStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSchoolSeminarStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSchoolSeminarStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SchoolSeminarAgreementGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowSchoolSeminarSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSchoolSeminarSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSchoolSeminarSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSchoolSeminarSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SchoolSeminarAgreementGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowSchoolSeminarEffect",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSchoolSeminarEffect",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSchoolSeminarEffect_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSchoolSeminarEffectVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SchoolSeminarAgreementGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ShowSchoolSeminarPaymentWithinThirtyDays",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSchoolSeminarPaymentWithinThirtyDays",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSchoolSeminarPaymentWithinThirtyDays_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSchoolSeminarPaymentWithinThirtyDaysVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SchoolSeminarAgreementGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "ShowSchoolSeminarPaymentBasedOnServiceAct",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowSchoolSeminarPaymentBasedOnServiceAct",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowSchoolSeminarPaymentBasedOnServiceAct_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowSchoolSeminarPaymentBasedOnServiceActVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SchoolSeminarAgreementGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "SchoolSeminarStateClassifier",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PageParameters_SchoolSeminarStateClassifier",
					"labelPosition": "above",
					"control": "$PageParameters_SchoolSeminarStateClassifier",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": "$IsPageParameters_SchoolSeminarStateClassifierVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"valueDetails": null,
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SchoolSeminarAgreementGridContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "SchoolSeminarContractDate",
				"values": {
					"type": "crt.DateTimePicker",
					"label": "$Resources.Strings.PageParameters_SchoolSeminarContractDate",
					"labelPosition": "above",
					"control": "$PageParameters_SchoolSeminarContractDate",
					"pickerType": "date",
					"visible": "$IsPageParameters_SchoolSeminarContractDateVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "SchoolSeminarAgreementGridContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "DbLicenseAgreementExpertPlatformsExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 10,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(DbLicenseAgreementExpertPlatformsExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsDbLicenseAgreementExpertPlatformsExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "DbLicenseAgreementExpertPlatformsGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "DbLicenseAgreementExpertPlatformsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowDbLicenseAgreementExpertPlatformsStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowDbLicenseAgreementExpertPlatformsStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowDbLicenseAgreementExpertPlatformsStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowDbLicenseAgreementExpertPlatformsStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "DbLicenseAgreementExpertPlatformsGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowDbLicenseAgreementExpertPlatformsSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowDbLicenseAgreementExpertPlatformsSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowDbLicenseAgreementExpertPlatformsSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowDbLicenseAgreementExpertPlatformsSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "DbLicenseAgreementExpertPlatformsGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowDbLicenseAgreementExpertPlatformsStateClassifier",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowDbLicenseAgreementExpertPlatformsStateClassifier",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowDbLicenseAgreementExpertPlatformsStateClassifier_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowDbLicenseAgreementExpertPlatformsStateClassifierVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "DbLicenseAgreementExpertPlatformsGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ShowDbLicenseAgreementExpertPlatformsEffect",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowDbLicenseAgreementExpertPlatformsEffect",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowDbLicenseAgreementExpertPlatformsEffect_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowDbLicenseAgreementExpertPlatformsEffectVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "DbLicenseAgreementExpertPlatformsGridContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "ShowDbLicenseAgreementExpertPlatformsDuration",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowDbLicenseAgreementExpertPlatformsDuration",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowDbLicenseAgreementExpertPlatformsDuration_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowDbLicenseAgreementExpertPlatformsDurationVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "DbLicenseAgreementExpertPlatformsGridContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "DbLicenseAgreementExpertPlatformsContractDate",
				"values": {
					"type": "crt.DateTimePicker",
					"label": "$Resources.Strings.PageParameters_DbLicenseAgreementExpertPlatformsContractDate",
					"placeholder": "",
					"readonly": false,
					"labelPosition": "above",
					"tooltip": "",
					"pickerType": "date",
					"control": "$PageParameters_DbLicenseAgreementExpertPlatformsContractDate",
					"visible": "$IsPageParameters_DbLicenseAgreementExpertPlatformsContractDateVisible",
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "DbLicenseAgreementExpertPlatformsGridContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "CalculationExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 11,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(CalculationExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsCalculationExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "insert",
				"name": "CalculationGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "CalculationExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowCalculationStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowCalculationStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowCalculationStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowCalculationStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "CalculationGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowCalculationSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowCalculationSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowCalculationSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowCalculationSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "CalculationGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "CalculationContractDate",
				"values": {
					"type": "crt.DateTimePicker",
					"label": "$Resources.Strings.PageParameters_CalculationContractDate",
					"labelPosition": "above",
					"control": "$PageParameters_CalculationContractDate",
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"pickerType": "date",
					"visible": "$IsPageParameters_CalculationContractDateVisible",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "CalculationGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "WaybillExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"colSpan": 1,
						"rowSpan": 1,
						"row": 12
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(WaybillExpansionPanel_title)#",
					"toggleType": "default",
					"togglePosition": "before",
					"expanded": true,
					"labelColor": "auto",
					"fullWidthHeader": false,
					"titleWidth": 20,
					"padding": {
						"top": "small",
						"bottom": "small",
						"left": "none",
						"right": "none"
					},
					"fitContent": true,
					"visible": "$IsWaybillExpansionPanelVisible",
					"alignItems": "stretch"
				},
				"parentName": "TopAreaProfileContainer",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "insert",
				"name": "WaybillGridContainer",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					},
					"alignItems": "stretch"
				},
				"parentName": "WaybillExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowWaybillStamp",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowWaybillStamp",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowWaybillStamp_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowWaybillStampVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "WaybillGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ShowWaybillSignature",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowWaybillSignature",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowWaybillSignature_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowWaybillSignatureVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "WaybillGridContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ShowWaybillDuration",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowWaybillDuration",
					"disabled": false,
					"inversed": false,
					"label": "#ResourceString(ShowWaybillDuration_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowWaybillDurationVisible",
					"readonly": false,
					"placeholder": "",
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "WaybillGridContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ShowWaybillPeriod",
				"values": {
					"type": "crt.Checkbox",
					"control": "$ShowWaybillPeriod",
					"label": "#ResourceString(ShowWaybillPeriod_label)#",
					"labelPosition": "right",
					"tooltip": "",
					"visible": "$IsShowWaybillPeriodVisible",
					"placeholder": "",
					"readonly": false,
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					}
				},
				"parentName": "WaybillGridContainer",
				"propertyName": "items",
				"index": 3
			}
		]/**SCHEMA_VIEW_CONFIG_DIFF*/,
		viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"attributes"
				],
				"values": {
					"PageParameters_PrintForms": {
						"modelConfig": {
							"path": "PageParameters.PrintForms"
						}
					},
					"PageParameters_Order": {
						"modelConfig": {
							"path": "PageParameters.Order"
						}
					},
					"IsServiceContractExpansionPanelVisible": {
						"value": false
					},
					"IsInvoiceFopExpansionPanelVisible": {
						"value": false
					},
					"IsInvoiceLlcExpansionPanelVisible": {
						"value": false
					},
					"IsAcceptanceActFopExpansionPanelVisible": {
						"value": false
					},
					"IsSeminarsOfflineExpansionPanelVisible": {
						"value": false
					},
					"IsSeminarsOnlineExpansionPanelVisible": {
						"value": false
					},
					"IsSeminarsOfflineUkraineExpansionPanelVisible": {
						"value": false
					},
					"IsSchoolSeminarAgreementExpansionPanelVisible": {
						"value": false
					},
					"IsDbLicenseAgreementExpertPlatformsExpansionPanelVisible": {
						"value": false
					},
					"IsCalculationExpansionPanelVisible": {
						"value": false
					},
					"IsWaybillExpansionPanelVisible": {
						"value": false
					},
					"IsFileExtensionComboBoxDisabled": {
						"value": true
					},
					"PageParameters_FileExtension": {
						"modelConfig": {
							"path": "PageParameters.FileExtension"
						}
					},
					"PageParameters_FileExtensionText": {
						"modelConfig": {
							"path": "PageParameters.FileExtensionText"
						}
					},
					"PageParameters_ContractServiceStateClassifier": {
						"modelConfig": {
							"path": "PageParameters.ContractServiceStateClassifier"
						}
					},
					"PageParameters_ContractServiceAccountTaxForm": {
						"modelConfig": {
							"path": "PageParameters.ContractServiceAccountTaxForm"
						}
					},
					"PrintFormSettingsList": {
						"isCollection": true,
						"viewModelConfig": {
							"attributes": {
								"Order": {
									"modelConfig": {
										"path": "PrintFormSettingsDS.Order"
									}
								},
								"Id": {
									"modelConfig": {
										"path": "PrintFormSettingsDS.Id"
									}
								},
								"PrintFormSetting": {
									"modelConfig": {
										"path": "PrintFormSettingsDS.PrintFormSetting"
									}
								},
								"SysModuleReport": {
									"modelConfig": {
										"path": "PrintFormSettingsDS.SysModuleReport"
									}
								},
								"BooleanValue": {
									"modelConfig": {
										"path": "PrintFormSettingsDS.BooleanValue"
									}
								},
								"DateValue": {
									"modelConfig": {
										"path": "PrintFormSettingsDS.DateValue"
									}
								},
								"GuidValue": {
									"modelConfig": {
										"path": "PrintFormSettingsDS.GuidValue"
									}
								}
							}
						},
						"modelConfig": {
							"path": "PrintFormSettingsDS",
							"filterAttributes": [
								{
									"name": "PrintFormSettingsDS_PredefinedFilter",
									"loadOnChange": true
								}
							]
						}
					},
					"IsShowContractServiceStampVisible": {
						"value": false
					},
					"IsShowContractServiceSignatureVisible": {
						"value": false
					},
					"IsShowContractServiceDateVisible": {
						"value": false
					},
					"IsShowContractServicePeriodVisible": {
						"value": false
					},
					"IsShowContractServiceDurationVisible": {
						"value": false
					},
					"IsUseContractServicePiecesUnitVisible": {
						"value": false
					},
					"IsShowContractServiceEffectVisible": {
						"value": false
					},
					"IsServiceContractPaymentFromActSigningDateVisible": {
						"value": false
					},
					"IsPageParameters_ContractServiceStateClassifierVisible": {
						"value": false
					},
					"IsPageParameters_ContractServiceAccountTaxFormVisible": {
						"value": false
					},
					"IsShowInvoiceFopStampVisible": {
						"value": false
					},
					"IsShowInvoiceFopSignatureVisible": {
						"value": false
					},
					"IsUseInvoiceFopPiecesUnitVisible": {
						"value": false
					},
					"IsShowInvoiceLlcSignatureVisible": {
						"value": false
					},
					"IsShowInvoiceLlcStampVisible": {
						"value": false
					},
					"IsShowInvoiceLlcDurationVisible": {
						"value": false
					},
					"IsShowAcceptanceActFopStampVisible": {
						"value": false
					},
					"IsShowAcceptanceActFopSignatureVisible": {
						"value": false
					},
					"IsShowAcceptanceActFopDateVisible": {
						"value": false
					},
					"IsShowAcceptanceActFopPeriodVisible": {
						"value": false
					},
					"IsShowAcceptanceActFopDurationVisible": {
						"value": false
					},
					"IsUseAcceptanceActFopUnitVisible": {
						"value": false
					},
					"IsPeriodicalsPurchaseContractPanelVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractStartDateVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractPressVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractNewspapersVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractPeriodicalsVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractMagazinesVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractIntervalVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractPeriodVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractEndDateVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractSignatureVisible": {
						"value": false
					},
					"IsShowPeriodicalsPurchaseContractStampVisible": {
						"value": false
					},
					"PrintFormSettingsDS_PredefinedFilter": {
						"value": {
							"items": {
								"empty_results": {
									"filterType": Terrasoft.FilterType.IS_NULL,
									"comparisonType": Terrasoft.ComparisonType.IS_NULL,
									"isEnabled": true,
									"leftExpression": {
										"expressionType": Terrasoft.ExpressionType.SCHEMA_COLUMN,
										"columnPath": "Id"
									},
									"dataValueType": Terrasoft.DataValueType.GUID,
									"isNull": true
								}
							},
							"logicalOperation": Terrasoft.LogicalOperatorType.AND,
							"isEnabled": true,
							"filterType": Terrasoft.FilterType.FILTER_GROUP,
							"rootSchemaName": "order_print_form_setting_values"
						}
					},
					"IsShowSeminarsOfflineStampVisible": {
						"value": false
					},
					"IsShowSeminarsOfflineSignatureVisible": {
						"value": false
					},
					"IsShowSeminarsOfflineEffectVisible": {
						"value": false
					},
					"IsShowSeminarsOfflineUkraineStampVisible": {
						"value": false
					},
					"IsShowSeminarsOfflineUkraineSignatureVisible": {
						"value": false
					},
					"IsShowSeminarsOfflineUkraineEffectVisible": {
						"value": false
					},
					"IsPageParameters_SeminarsOfflineStateClassifierVisible": {
						"value": false
					},
					"IsPageParameters_SeminarsOfflineContractDateVisible": {
						"value": false
					},
					"IsShowSchoolSeminarStampVisible": {
						"value": false
					},
					"IsShowSchoolSeminarSignatureVisible": {
						"value": false
					},
					"IsShowSchoolSeminarEffectVisible": {
						"value": false
					},
					"IsShowSchoolSeminarPaymentWithinThirtyDaysVisible": {
						"value": false
					},
					"IsShowSchoolSeminarPaymentBasedOnServiceActVisible": {
						"value": false
					},
					"IsPageParameters_SchoolSeminarStateClassifierVisible": {
						"value": false
					},
					"IsPageParameters_SchoolSeminarContractDateVisible": {
						"value": false
					},
					"IsPageParameters_SeminarsOfflineUkraineStateClassifierVisible": {
						"value": false
					},
					"IsPageParameters_SeminarsOfflineUkraineContractDateVisible": {
						"value": false
					},
					"PageParameters_SeminarsOfflineStateClassifier": {
						"modelConfig": {
							"path": "PageParameters.SeminarsOfflineStateClassifier"
						}
					},
					"PageParameters_SeminarsOfflineContractDate": {
						"modelConfig": {
							"path": "PageParameters.SeminarsOfflineContractDate"
						},
						"validators": {
							"required": {
								"type": "crt.Required"
							}
						}
					},
					"IsShowSeminarsOnlineStampVisible": {
						"value": false
					},
					"IsShowSeminarsOnlineSignatureVisible": {
						"value": false
					},
					"IsShowSeminarsOnlineEffectVisible": {
						"value": false
					},
					"IsPageParameters_SeminarsOnlineStateClassifierVisible": {
						"value": false
					},
					"IsPageParameters_SeminarsOnlineContractDateVisible": {
						"value": false
					},
					"PageParameters_SeminarsOnlineStateClassifier": {
						"modelConfig": {
							"path": "PageParameters.SeminarsOnlineStateClassifier"
						}
					},
					"PageParameters_SeminarsOnlineContractDate": {
						"modelConfig": {
							"path": "PageParameters.SeminarsOnlineContractDate"
						},
						"validators": {
							"required": {
								"type": "crt.Required"
							}
						}
					},
					"PageParameters_SeminarsOfflineUkraineStateClassifier": {
						"modelConfig": {
							"path": "PageParameters.SeminarsOfflineUkraineStateClassifier"
						}
					},
					"PageParameters_SeminarsOfflineUkraineContractDate": {
						"modelConfig": {
							"path": "PageParameters.SeminarsOfflineUkraineContractDate"
						},
						"validators": {
							"required": {
								"type": "crt.Required"
							}
						}
					},
					"PageParameters_SchoolSeminarStateClassifier": {
						"modelConfig": {
							"path": "PageParameters.SchoolSeminarStateClassifier"
						}
					},
					"PageParameters_SchoolSeminarContractDate": {
						"modelConfig": {
							"path": "PageParameters.SchoolSeminarContractDate"
						},
						"validators": {
							"required": {
								"type": "crt.Required"
							}
						}
					},
					"IsShowDbLicenseAgreementExpertPlatformsStampVisible": {
						"value": false
					},
					"IsShowDbLicenseAgreementExpertPlatformsSignatureVisible": {
						"value": false
					},
					"IsShowDbLicenseAgreementExpertPlatformsStateClassifierVisible": {
						"value": false
					},
					"IsShowDbLicenseAgreementExpertPlatformsEffectVisible": {
						"value": false
					},
					"IsShowDbLicenseAgreementExpertPlatformsDurationVisible": {
						"value": false
					},
					"IsShowWaybillDurationVisible": {
						"value": false
					},
					"IsShowWaybillPeriodVisible": {
						"value": false
					},
					"IsPageParameters_DbLicenseAgreementExpertPlatformsContractDateVisible": {
						"value": false
					},
					"PageParameters_DbLicenseAgreementExpertPlatformsContractDate": {
						"modelConfig": {
							"path": "PageParameters.DbLicenseAgreementExpertPlatformsContractDate"
						},
						"validators": {
							"required": {
								"type": "crt.Required"
							}
						}
					},
					"IsShowCalculationStampVisible": {
						"value": false
					},
					"IsShowWaybillStampVisible": {
						"value": false
					},
					"IsShowCalculationSignatureVisible": {
						"value": false
					},
					"IsShowWaybillSignatureVisible": {
						"value": false
					},
					"IsPageParameters_CalculationContractDateVisible": {
						"value": false,
						"modelConfig": {}
					},
					"PageParameters_CalculationContractDate": {
						"modelConfig": {
							"path": "PageParameters.CalculationContractDate"
						},
						"validators": {
							"required": {
								"type": "crt.Required"
							}
						}
					}
				}
			}
		]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
		modelConfigDiff: /**SCHEMA_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [],
				"values": {
					"dataSources": {
						"PrintFormSettingsDS": {
							"type": "crt.EntityDataSource",
							"scope": "viewElement",
							"config": {
								"entitySchemaName": "order_print_form_setting_values"
							}
						}
					}
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.EdlPrintFormSettings_PreconfiguredPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});