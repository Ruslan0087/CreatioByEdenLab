define("EdlReceipts_FormPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "remove",
				"name": "SideContainer"
			},
			{
				"operation": "remove",
				"name": "SideAreaProfileContainer"
			},
			{
				"operation": "merge",
				"name": "CenterContainer",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "Tabs",
				"values": {
					"styleType": "default",
					"mode": "tab",
					"bodyBackgroundColor": "primary-contrast-500",
					"selectedTabTitleColor": "auto",
					"tabTitleColor": "auto",
					"underlineSelectedTabColor": "auto",
					"headerBackgroundColor": "auto",
					"visible": true,
					"stretch": true
				}
			},
			{
				"operation": "merge",
				"name": "GeneralInfoTabContainer",
				"values": {
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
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
				}
			},
			{
				"operation": "merge",
				"name": "CardToggleTabPanel",
				"values": {
					"styleType": "default",
					"bodyBackgroundColor": "primary-contrast-500",
					"selectedTabTitleColor": "auto",
					"tabTitleColor": "auto",
					"underlineSelectedTabColor": "auto",
					"headerBackgroundColor": "auto"
				}
			},
			{
				"operation": "merge",
				"name": "Feed",
				"values": {
					"dataSourceName": "PDS",
					"entitySchemaName": "BtcReceipt"
				}
			},
			{
				"operation": "merge",
				"name": "AttachmentList",
				"values": {
					"recordColumnName": "BtcReceipt",
					"columns": [
						{
							"id": "0af4949a-bed4-4077-bf8d-bd4070567f4f",
							"code": "AttachmentListDS_Name",
							"caption": "#ResourceString(AttachmentListDS_Name)#",
							"dataValueType": 28,
							"width": 200
						}
					]
				}
			},
			{
				"operation": "insert",
				"name": "GridContainer_c9yvu0w",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"rows": "minmax(max-content, 32px)",
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"items": [],
					"fitContent": true,
					"padding": {
						"top": "medium",
						"right": "large",
						"bottom": "medium",
						"left": "large"
					},
					"color": "primary",
					"borderRadius": "medium",
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "CardContentContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_uliyuwi",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.GridContainer",
					"columns": [
						"minmax(32px, 1fr)",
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
				"parentName": "GridContainer_c9yvu0w",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcName",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcName_lubj93k",
					"labelPosition": "above",
					"control": "$PDS_BtcName_lubj93k",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcOperationType",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcOperationType_j1rw72u",
					"labelPosition": "above",
					"control": "$PDS_BtcOperationType_j1rw72u",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "addRecord_qpomdyi",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_qpomdyi_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcOperationType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcDateDocument",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_BtcDateDocument_nv1rdvr",
					"labelPosition": "above",
					"control": "$PDS_BtcDateDocument_nv1rdvr",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcAmount",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcAmount_0l18bu4",
					"labelPosition": "above",
					"control": "$PDS_BtcAmount_0l18bu4",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": "#ResourceString(BtcAmount_tooltip)#"
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcOperationDate",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "datetime",
					"label": "$Resources.Strings.PDS_BtcOperationDate_41r1sp7",
					"labelPosition": "above",
					"control": "$PDS_BtcOperationDate_41r1sp7"
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcBuyerSupplierDocument",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcBuyerSupplierDocument_qoff88q",
					"labelPosition": "above",
					"control": "$PDS_BtcBuyerSupplierDocument_qoff88q",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "addRecord_wbhw3nw",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_wbhw3nw_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcBuyerSupplierDocument",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcOrder",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcOrder_l7d1x80",
					"labelPosition": "above",
					"control": "$PDS_BtcOrder_l7d1x80",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "addRecord_h6lws0u",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_h6lws0u_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcOrder",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcReceiptStatus",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcReceiptStatus_fgitsjv",
					"labelPosition": "above",
					"control": "$PDS_BtcReceiptStatus_fgitsjv",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List"
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "addRecord_82prmkw",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_82prmkw_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcReceiptStatus",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcSupplier",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcSupplier",
					"labelPosition": "above",
					"control": "$BtcSupplier",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "addRecord_r8lsqkg",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_r8lsqkg_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcSupplier",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcAccount",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcAccount",
					"labelPosition": "above",
					"control": "$BtcAccount",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "addRecord_hh38gwb",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_hh38gwb_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcAccount",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcDocument",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcDocument_0bg8iiz",
					"labelPosition": "above",
					"control": "$PDS_BtcDocument_0bg8iiz",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "insert",
				"name": "BtcRozpodileno",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcRozpodileno_z68ju34",
					"labelPosition": "above",
					"control": "$PDS_BtcRozpodileno_z68ju34",
					"readonly": true
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "insert",
				"name": "BtcContact",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcContact",
					"labelPosition": "above",
					"control": "$BtcContact",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 12
			},
			{
				"operation": "insert",
				"name": "addRecord_mw85pcj",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_mw85pcj_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcContact",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcOperationCode",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcOperationCode_w7p7ywc",
					"labelPosition": "above",
					"control": "$PDS_BtcOperationCode_w7p7ywc",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 13
			},
			{
				"operation": "insert",
				"name": "BtcRaspredelenie",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcRaspredelenie_twuz6t2",
					"labelPosition": "above",
					"control": "$PDS_BtcRaspredelenie_twuz6t2",
					"readonly": true
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 14
			},
			{
				"operation": "insert",
				"name": "BtcOrganisationMFO",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcOrganisationMFO_99tmuk7",
					"labelPosition": "above",
					"control": "$PDS_BtcOrganisationMFO_99tmuk7",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 15
			},
			{
				"operation": "insert",
				"name": "BtcCorrespondentMFOBank",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcCorrespondentMFOBank_fhb43bq",
					"labelPosition": "above",
					"control": "$PDS_BtcCorrespondentMFOBank_fhb43bq",
					"readonly": true
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 16
			},
			{
				"operation": "insert",
				"name": "BtcIsDuplicate",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcIsDuplicate_dhgxdbp",
					"labelPosition": "above",
					"control": "$PDS_BtcIsDuplicate_dhgxdbp",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 17
			},
			{
				"operation": "insert",
				"name": "BtcPovernennya",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcPovernennya_6gf39tw",
					"labelPosition": "above",
					"control": "$PDS_BtcPovernennya_6gf39tw",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 18
			},
			{
				"operation": "insert",
				"name": "BtcCorrespondentBank",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 6,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcCorrespondentBank_7gzsb8t",
					"labelPosition": "above",
					"control": "$PDS_BtcCorrespondentBank_7gzsb8t",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 19
			},
			{
				"operation": "insert",
				"name": "BtcCorrespondent",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 6,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcCorrespondent_anpyocy",
					"labelPosition": "above",
					"control": "$PDS_BtcCorrespondent_anpyocy",
					"readonly": true
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 20
			},
			{
				"operation": "insert",
				"name": "BtcMainReceipt",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 6,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcMainReceipt_hlogae3",
					"labelPosition": "above",
					"control": "$PDS_BtcMainReceipt_hlogae3",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 21
			},
			{
				"operation": "insert",
				"name": "addRecord_p2zozhb",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_p2zozhb_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcMainReceipt",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcOrganizationEdrpou",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcOrganizationEdrpou_iyu94ts",
					"labelPosition": "above",
					"control": "$PDS_BtcOrganizationEdrpou_iyu94ts",
					"readonly": true,
					"tooltip": "#ResourceString(BtcOrganizationEdrpou_tooltip)#"
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 22
			},
			{
				"operation": "insert",
				"name": "BtcCorrespondentEdrpou",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcCorrespondentEdrpou_pundez2",
					"labelPosition": "above",
					"control": "$PDS_BtcCorrespondentEdrpou_pundez2"
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 23
			},
			{
				"operation": "insert",
				"name": "EdlOperationProcessError",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 7,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_EdlOperationProcessError_2i1cypf",
					"labelPosition": "above",
					"control": "$PDS_EdlOperationProcessError_2i1cypf",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 24
			},
			{
				"operation": "insert",
				"name": "addRecord_o0eary3",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_o0eary3_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "EdlOperationProcessError",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcOrganizationBankAccount",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcOrganizationBankAccount_xih8f0d",
					"labelPosition": "above",
					"control": "$PDS_BtcOrganizationBankAccount_xih8f0d",
					"readonly": true,
					"tooltip": "#ResourceString(BtcOrganizationBankAccount_tooltip)#"
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 25
			},
			{
				"operation": "insert",
				"name": "BtcCorrespondentAccount",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcCorrespondentAccount_7u2pz6i",
					"labelPosition": "above",
					"control": "$PDS_BtcCorrespondentAccount_7u2pz6i",
					"readonly": true
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 26
			},
			{
				"operation": "insert",
				"name": "BtcSupplierBillingInfo",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 9,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcSupplierBillingInfo_kkz3nb8",
					"labelPosition": "above",
					"control": "$PDS_BtcSupplierBillingInfo_kkz3nb8",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"readonly": true
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 27
			},
			{
				"operation": "insert",
				"name": "addRecord_xjfwq04",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_xjfwq04_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcSupplierBillingInfo",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcAccountBillingInfo",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 9,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcAccountBillingInfo_e99jom6",
					"labelPosition": "above",
					"control": "$PDS_BtcAccountBillingInfo_e99jom6",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"readonly": true
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 28
			},
			{
				"operation": "insert",
				"name": "addRecord_dh03hs3",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_dh03hs3_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcAccountBillingInfo",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcPurposeOfPayment",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 10,
						"colSpan": 4,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcPurposeOfPayment_80kyvvx",
					"labelPosition": "above",
					"control": "$PDS_BtcPurposeOfPayment_80kyvvx",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 29
			},
			{
				"operation": "insert",
				"name": "BtcCurrency",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 11,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcCurrency_p2rhg65",
					"labelPosition": "above",
					"control": "$PDS_BtcCurrency_p2rhg65",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List"
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 30
			},
			{
				"operation": "insert",
				"name": "addRecord_es22qwt",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_es22qwt_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcCurrency",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcComment",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 11,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcComment_crrhyfh",
					"labelPosition": "above",
					"control": "$PDS_BtcComment_crrhyfh"
				},
				"parentName": "GridContainer_uliyuwi",
				"propertyName": "items",
				"index": 31
			},
			{
				"operation": "insert",
				"name": "ChildOperationsExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ChildOperationsExpansionPanel_title)#",
					"toggleType": "material",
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
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_8p1wugq",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "ChildOperationsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_t05y22r",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"gap": "none",
					"alignItems": "center",
					"items": [],
					"layoutConfig": {
						"colSpan": 1,
						"column": 1,
						"row": 1,
						"rowSpan": 1
					}
				},
				"parentName": "GridContainer_8p1wugq",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddBtn_abunnv3",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_abunnv3_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "BtcReceipt",
							"defaultValues": [
								{
									"attributeName": "BtcIsManualRecord",
									"value": null
								},
								{
									"attributeName": "BtcOperationType",
									"value": null
								}
							]
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "FlexContainer_t05y22r",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_0ncb0pi",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_0ncb0pi_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload"
							},
							"dataSourceName": "GridDetail_er6k3j2DS"
						}
					}
				},
				"parentName": "FlexContainer_t05y22r",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_of7o8sf",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_of7o8sf_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_t05y22r",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_g90hz8o",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_g90hz8o_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_er6k3j2"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_of7o8sf",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_p3x0fbs",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_p3x0fbs_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcReceipt"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_of7o8sf",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_2h2wy4y",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_2h2wy4y_placeholder)#",
					"iconOnly": true,
					"targetAttributes": [
						"GridDetail_er6k3j2"
					]
				},
				"parentName": "FlexContainer_t05y22r",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_1ifzhqh",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "ChildOperationsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ChildOperationsList",
				"values": {
					"type": "crt.DataGrid",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 6
					},
					"features": {
						"rows": {
							"selection": {
								"enable": true,
								"multiple": true
							}
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_er6k3j2",
					"activeRow": "$GridDetail_er6k3j2_ActiveRow",
					"selectionState": "$GridDetail_er6k3j2_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_er6k3j2_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_er6k3j2DS_Id",
					"columns": [
						{
							"id": "4d13f048-0b25-3fb4-0cc1-93c1c0591250",
							"code": "GridDetail_er6k3j2DS_BtcName",
							"caption": "#ResourceString(GridDetail_er6k3j2DS_BtcName)#",
							"dataValueType": 1
						},
						{
							"id": "ab538e16-81d5-6200-7f86-ad1e2026d005",
							"code": "GridDetail_er6k3j2DS_BtcNotes",
							"path": "BtcNotes",
							"caption": "#ResourceString(GridDetail_er6k3j2DS_BtcNotes)#",
							"dataValueType": 29,
							"width": 380.99998474121094
						},
						{
							"id": "2c6b37da-1668-2aee-3666-c9769065184b",
							"code": "GridDetail_er6k3j2DS_BtcDate",
							"path": "BtcDate",
							"caption": "#ResourceString(GridDetail_er6k3j2DS_BtcDate)#",
							"dataValueType": 8,
							"width": 238
						},
						{
							"id": "85d56c80-78f6-49ad-1cf8-a45db1a44799",
							"code": "GridDetail_er6k3j2DS_BtcAmount",
							"path": "BtcAmount",
							"caption": "#ResourceString(GridDetail_er6k3j2DS_BtcAmount)#",
							"dataValueType": 32,
							"width": 251.9957275390625
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_1ifzhqh",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_er6k3j2_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_er6k3j2DS",
							"filters": "$GridDetail_er6k3j2 | crt.ToCollectionFilters : 'GridDetail_er6k3j2' : $GridDetail_er6k3j2_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_er6k3j2_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "ChildOperationsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_er6k3j2_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_er6k3j2DS",
							"filters": "$GridDetail_er6k3j2 | crt.ToCollectionFilters : 'GridDetail_er6k3j2' : $GridDetail_er6k3j2_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_er6k3j2_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_er6k3j2_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_er6k3j2_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_er6k3j2",
							"filters": "$GridDetail_er6k3j2 | crt.ToCollectionFilters : 'GridDetail_er6k3j2' : $GridDetail_er6k3j2_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_er6k3j2_SelectionState"
						}
					}
				},
				"parentName": "ChildOperationsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_er6k3j2_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_er6k3j2DS",
							"filters": "$GridDetail_er6k3j2 | crt.ToCollectionFilters : 'GridDetail_er6k3j2' : $GridDetail_er6k3j2_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_er6k3j2_SelectionState"
						}
					}
				},
				"parentName": "ChildOperationsList",
				"propertyName": "bulkActions",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "UnpaidOrdersExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(UnpaidOrdersExpansionPanel_title)#",
					"toggleType": "material",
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
					"visible": true,
					"alignItems": "stretch"
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_iak0n9o",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "UnpaidOrdersExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_z9a6hve",
				"values": {
					"type": "crt.FlexContainer",
					"direction": "row",
					"gap": "none",
					"alignItems": "center",
					"items": [],
					"layoutConfig": {
						"colSpan": 1,
						"column": 1,
						"row": 1,
						"rowSpan": 1
					}
				},
				"parentName": "GridContainer_iak0n9o",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddBtn_c5fcw5j",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_c5fcw5j_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "Order"
						}
					}
				},
				"parentName": "FlexContainer_z9a6hve",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_cku3lr9",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_cku3lr9_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload"
							},
							"dataSourceName": "GridDetail_hwecvbiDS"
						}
					}
				},
				"parentName": "FlexContainer_z9a6hve",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "CreateServiceOperationButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(CreateServiceOperationButton_caption)#",
					"color": "default",
					"disabled": false,
					"size": "medium",
					"iconPosition": "only-icon",
					"visible": true,
					"icon": "disk-warn-button-icon",
					"clicked": {
						"request": "edl.CreateServiceOperationButtonClickRequest"
					}
				},
				"parentName": "FlexContainer_z9a6hve",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_qoi5y8u",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_qoi5y8u_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_z9a6hve",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_q17a7vp",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_q17a7vp_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_hwecvbi"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_qoi5y8u",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_46p79y8",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_46p79y8_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Order"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_qoi5y8u",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_ou5bell",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "UnpaidOrdersExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UnpaidOrdersList",
				"values": {
					"type": "crt.DataGrid",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 6
					},
					"features": {
						"rows": {
							"selection": false
						},
						"editable": {
							"enable": false,
							"itemsCreation": false
						}
					},
					"items": "$GridDetail_hwecvbi",
					"activeRow": "$GridDetail_hwecvbi_ActiveRow",
					"selectionState": "$GridDetail_hwecvbi_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_hwecvbi_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_hwecvbiDS_Id",
					"columns": [
						{
							"id": "bfd66c0c-4dd2-fdc0-2858-07923fc93919",
							"code": "GridDetail_hwecvbiDS_Number",
							"caption": "#ResourceString(GridDetail_hwecvbiDS_Number)#",
							"dataValueType": 28,
							"width": 250
						},
						{
							"id": "c6a4b8ea-04e4-cc2d-7686-2d9415e34d28",
							"code": "GridDetail_hwecvbiDS_Account",
							"path": "Account",
							"caption": "#ResourceString(GridDetail_hwecvbiDS_Account)#",
							"dataValueType": 10,
							"referenceSchemaName": "Account",
							"width": 267
						},
						{
							"id": "bd7d6c53-5f0e-df6f-8035-e2c97fedb282",
							"code": "GridDetail_hwecvbiDS_Date",
							"path": "Date",
							"caption": "#ResourceString(GridDetail_hwecvbiDS_Date)#",
							"dataValueType": 7
						},
						{
							"id": "734cee9e-2479-bae2-5979-0e702c54988c",
							"code": "GridDetail_hwecvbiDS_Owner",
							"path": "Owner",
							"caption": "#ResourceString(GridDetail_hwecvbiDS_Owner)#",
							"dataValueType": 10,
							"referenceSchemaName": "Contact",
							"width": 262
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_ou5bell",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_hwecvbi_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_hwecvbiDS",
							"filters": "$GridDetail_hwecvbi | crt.ToCollectionFilters : 'GridDetail_hwecvbi' : $GridDetail_hwecvbi_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_hwecvbi_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "UnpaidOrdersList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_hwecvbi_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_hwecvbiDS",
							"filters": "$GridDetail_hwecvbi | crt.ToCollectionFilters : 'GridDetail_hwecvbi' : $GridDetail_hwecvbi_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_hwecvbi_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_hwecvbi_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_hwecvbi_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_hwecvbi",
							"filters": "$GridDetail_hwecvbi | crt.ToCollectionFilters : 'GridDetail_hwecvbi' : $GridDetail_hwecvbi_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_hwecvbi_SelectionState"
						}
					}
				},
				"parentName": "UnpaidOrdersList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_hwecvbi_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_hwecvbiDS",
							"filters": "$GridDetail_hwecvbi | crt.ToCollectionFilters : 'GridDetail_hwecvbi' : $GridDetail_hwecvbi_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_hwecvbi_SelectionState"
						}
					}
				},
				"parentName": "UnpaidOrdersList",
				"propertyName": "bulkActions",
				"index": 2
			}
		]/**SCHEMA_VIEW_CONFIG_DIFF*/,
		viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"attributes"
				],
				"values": {
					"BtcName": {
						"modelConfig": {
							"path": "PDS.BtcName"
						}
					},
					"PDS_BtcName_lubj93k": {
						"modelConfig": {
							"path": "PDS.BtcName"
						}
					},
					"PDS_BtcOperationDate_41r1sp7": {
						"modelConfig": {
							"path": "PDS.BtcOperationDate"
						}
					},
					"BtcSupplier": {
						"modelConfig": {
							"path": "PDS.BtcSupplier"
						}
					},
					"PDS_BtcOperationType_j1rw72u": {
						"modelConfig": {
							"path": "PDS.BtcOperationType"
						}
					},
					"PDS_BtcBuyerSupplierDocument_qoff88q": {
						"modelConfig": {
							"path": "PDS.BtcBuyerSupplierDocument"
						}
					},
					"BtcAccount": {
						"modelConfig": {
							"path": "PDS.BtcAccount"
						}
					},
					"BtcContact": {
						"modelConfig": {
							"path": "PDS.BtcContact"
						}
					},
					"PDS_BtcDateDocument_nv1rdvr": {
						"modelConfig": {
							"path": "PDS.BtcDateDocument"
						}
					},
					"PDS_BtcAmount_0l18bu4": {
						"modelConfig": {
							"path": "PDS.BtcAmount"
						}
					},
					"PDS_BtcOrder_l7d1x80": {
						"modelConfig": {
							"path": "PDS.BtcOrder"
						}
					},
					"PDS_BtcReceiptStatus_fgitsjv": {
						"modelConfig": {
							"path": "PDS.BtcReceiptStatus"
						}
					},
					"PDS_BtcDocument_0bg8iiz": {
						"modelConfig": {
							"path": "PDS.BtcDocument"
						}
					},
					"PDS_BtcOperationCode_w7p7ywc": {
						"modelConfig": {
							"path": "PDS.BtcOperationCode"
						}
					},
					"PDS_BtcRozpodileno_z68ju34": {
						"modelConfig": {
							"path": "PDS.BtcRozpodileno"
						}
					},
					"PDS_BtcRaspredelenie_twuz6t2": {
						"modelConfig": {
							"path": "PDS.BtcRaspredelenie"
						}
					},
					"PDS_BtcPovernennya_6gf39tw": {
						"modelConfig": {
							"path": "PDS.BtcPovernennya"
						}
					},
					"PDS_BtcIsDuplicate_dhgxdbp": {
						"modelConfig": {
							"path": "PDS.BtcIsDuplicate"
						}
					},
					"PDS_BtcMainReceipt_hlogae3": {
						"modelConfig": {
							"path": "PDS.BtcMainReceipt"
						}
					},
					"PDS_EdlOperationProcessError_2i1cypf": {
						"modelConfig": {
							"path": "PDS.EdlOperationProcessError"
						}
					},
					"PDS_BtcCorrespondentMFOBank_fhb43bq": {
						"modelConfig": {
							"path": "PDS.BtcCorrespondentMFOBank"
						}
					},
					"PDS_BtcCorrespondent_anpyocy": {
						"modelConfig": {
							"path": "PDS.BtcCorrespondent"
						}
					},
					"PDS_BtcCorrespondentEdrpou_pundez2": {
						"modelConfig": {
							"path": "PDS.BtcCorrespondentEdrpou"
						}
					},
					"PDS_BtcCorrespondentAccount_7u2pz6i": {
						"modelConfig": {
							"path": "PDS.BtcCorrespondentAccount"
						}
					},
					"PDS_BtcAccountBillingInfo_e99jom6": {
						"modelConfig": {
							"path": "PDS.BtcAccountBillingInfo"
						}
					},
					"PDS_BtcPurposeOfPayment_80kyvvx": {
						"modelConfig": {
							"path": "PDS.BtcPurposeOfPayment"
						}
					},
					"PDS_BtcComment_crrhyfh": {
						"modelConfig": {
							"path": "PDS.BtcComment"
						}
					},
					"PDS_BtcCurrency_p2rhg65": {
						"modelConfig": {
							"path": "PDS.BtcCurrency"
						}
					},
					"PDS_BtcOrganisationMFO_99tmuk7": {
						"modelConfig": {
							"path": "PDS.BtcOrganisationMFO"
						}
					},
					"PDS_BtcCorrespondentBank_7gzsb8t": {
						"modelConfig": {
							"path": "PDS.BtcCorrespondentBank"
						}
					},
					"PDS_BtcOrganizationEdrpou_iyu94ts": {
						"modelConfig": {
							"path": "PDS.BtcOrganizationEdrpou"
						}
					},
					"PDS_BtcOrganizationBankAccount_xih8f0d": {
						"modelConfig": {
							"path": "PDS.BtcOrganizationBankAccount"
						}
					},
					"PDS_BtcSupplierBillingInfo_kkz3nb8": {
						"modelConfig": {
							"path": "PDS.BtcSupplierBillingInfo"
						}
					},
					"BtcIsManualRecord": {
						"modelConfig": {
							"path": "PDS.BtcIsManualRecord"
						}
					},
					"GridDetail_er6k3j2": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_er6k3j2DS"
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_er6k3j2DS_BtcName": {
									"modelConfig": {
										"path": "GridDetail_er6k3j2DS.BtcName"
									}
								},
								"GridDetail_er6k3j2DS_BtcNotes": {
									"modelConfig": {
										"path": "GridDetail_er6k3j2DS.BtcNotes"
									}
								},
								"GridDetail_er6k3j2DS_BtcDate": {
									"modelConfig": {
										"path": "GridDetail_er6k3j2DS.BtcDate"
									}
								},
								"GridDetail_er6k3j2DS_BtcAmount": {
									"modelConfig": {
										"path": "GridDetail_er6k3j2DS.BtcAmount"
									}
								},
								"GridDetail_er6k3j2DS_Id": {
									"modelConfig": {
										"path": "GridDetail_er6k3j2DS.Id"
									}
								}
							}
						}
					},
					"GridDetail_hwecvbi": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_hwecvbiDS",
							"filterAttributes": [
								{
									"loadOnChange": true,
									"name": "GridDetail_hwecvbi_PredefinedFilter"
								},
								{
									"loadOnChange": true,
									"name": "OrdersList_Organization_PredefinedFilter"
								},
								{
									"loadOnChange": true,
									"name": "OrdersList_Account_PredefinedFilter"
								},
								{
									"loadOnChange": true,
									"name": "OrdersList_Contact_PredefinedFilter"
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_hwecvbiDS_Number": {
									"modelConfig": {
										"path": "GridDetail_hwecvbiDS.Number"
									}
								},
								"GridDetail_hwecvbiDS_Account": {
									"modelConfig": {
										"path": "GridDetail_hwecvbiDS.Account"
									}
								},
								"GridDetail_hwecvbiDS_Date": {
									"modelConfig": {
										"path": "GridDetail_hwecvbiDS.Date"
									}
								},
								"GridDetail_hwecvbiDS_Owner": {
									"modelConfig": {
										"path": "GridDetail_hwecvbiDS.Owner"
									}
								},
								"GridDetail_hwecvbiDS_Id": {
									"modelConfig": {
										"path": "GridDetail_hwecvbiDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_hwecvbi_PredefinedFilter": {
						"value": {
							"items": {
								"130e081e-dba6-4495-a6f2-695575245985": {
									"filterType": 4,
									"comparisonType": 4,
									"isEnabled": true,
									"trimDateTimeParameterToDate": false,
									"leftExpression": {
										"expressionType": 0,
										"columnPath": "PaymentStatus"
									},
									"isAggregative": false,
									"dataValueType": 10,
									"referenceSchemaName": "OrderPaymentStatus",
									"rightExpressions": [
										{
											"expressionType": 2,
											"parameter": {
												"dataValueType": 10,
												"value": {
													"Name": "Оплачено повністю",
													"Id": "4721338e-a5f1-4529-96be-d3f311518812",
													"value": "4721338e-a5f1-4529-96be-d3f311518812",
													"displayValue": "Оплачено повністю"
												}
											}
										}
									]
								}
							},
							"logicalOperation": 0,
							"isEnabled": true,
							"filterType": 6,
							"rootSchemaName": "Order"
						}
					},
					"OrdersList_Organization_PredefinedFilter": {
						"value": null
					},
					"OrdersList_Account_PredefinedFilter": {
						"value": null
					},
					"OrdersList_Contact_PredefinedFilter": {
						"value": null
					}
				}
			},
			{
				"operation": "merge",
				"path": [
					"attributes",
					"Id",
					"modelConfig"
				],
				"values": {
					"path": "PDS.Id"
				}
			}
		]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
		modelConfigDiff: /**SCHEMA_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [],
				"values": {
					"primaryDataSourceName": "PDS",
					"dependencies": {
						"GridDetail_er6k3j2DS": [
							{
								"attributePath": "BtcMainReceipt",
								"relationPath": "PDS.Id"
							}
						]
					}
				}
			},
			{
				"operation": "merge",
				"path": [
					"dataSources"
				],
				"values": {
					"PDS": {
						"type": "crt.EntityDataSource",
						"config": {
							"entitySchemaName": "BtcReceipt"
						},
						"scope": "page"
					},
					"GridDetail_er6k3j2DS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcReceipt",
							"attributes": {
								"BtcName": {
									"path": "BtcName"
								},
								"BtcNotes": {
									"path": "BtcNotes"
								},
								"BtcDate": {
									"path": "BtcDate"
								},
								"BtcAmount": {
									"path": "BtcAmount"
								}
							}
						}
					},
					"GridDetail_hwecvbiDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Order",
							"attributes": {
								"Number": {
									"path": "Number"
								},
								"Account": {
									"path": "Account"
								},
								"Date": {
									"path": "Date"
								},
								"Owner": {
									"path": "Owner"
								}
							}
						}
					}
				}
			},
			{
				"operation": "merge",
				"path": [
					"dataSources",
					"AttachmentListDS",
					"config"
				],
				"values": {
					"entitySchemaName": "BtcReceiptFile"
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.EdlReceipts_FormPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});