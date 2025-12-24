define("EdlLots_FormPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "CancelButton",
				"values": {
					"color": "default",
					"size": "large",
					"iconPosition": "only-text"
				}
			},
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
					"headerBackgroundColor": "auto"
				}
			},
			{
				"operation": "merge",
				"name": "GeneralInfoTab",
				"values": {
					"iconPosition": "only-text"
				}
			},
			{
				"operation": "merge",
				"name": "GeneralInfoTabContainer",
				"values": {
					"columns": [
						"minmax(64px, 1fr)",
						"minmax(64px, 1fr)",
						"minmax(64px, 1fr)"
					],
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
					"entitySchemaName": "BtcLot"
				}
			},
			{
				"operation": "merge",
				"name": "AttachmentList",
				"values": {
					"recordColumnName": "BtcLot",
					"columns": [
						{
							"id": "82482065-2499-45f9-9504-fe2e6c78ece4",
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
				"name": "GridContainer_qtv5n7g",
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
				"name": "GridContainer_ov4goef",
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
				"parentName": "GridContainer_qtv5n7g",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CreatedOn",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_CreatedOn_rsna1by",
					"labelPosition": "above",
					"control": "$PDS_CreatedOn_rsna1by"
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLotName",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcLotName_xrhqtfu",
					"labelPosition": "above",
					"control": "$PDS_BtcLotName_xrhqtfu",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcLotResponsible",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcLotResponsible_7kcqan4",
					"labelPosition": "above",
					"control": "$PDS_BtcLotResponsible_7kcqan4",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "addRecord_5szf0d5",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcLotResponsible",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLotType",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcLotType",
					"labelPosition": "above",
					"control": "$BtcLotType",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "addRecord_4fxev38",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcLotType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcPriceList",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcPriceList_u046st5",
					"labelPosition": "above",
					"control": "$PDS_BtcPriceList_u046st5",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcLotNakaz",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcLotNakaz",
					"labelPosition": "above",
					"control": "$BtcLotNakaz",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "addRecord_tmz1ded",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcLotNakaz",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcCoolShop",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcCoolShop_pmuamhl",
					"labelPosition": "right",
					"control": "$PDS_BtcCoolShop_pmuamhl",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "BtcSubscribeShop",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcSubscribeShop_1ofs1ew",
					"labelPosition": "right",
					"control": "$PDS_BtcSubscribeShop_1ofs1ew",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "BtcOrderStage",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcOrderStage",
					"labelPosition": "above",
					"control": "$BtcOrderStage",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "addRecord_kuo11tr",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcOrderStage",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcSet",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcSet_kvllz2i",
					"labelPosition": "right",
					"control": "$PDS_BtcSet_kvllz2i"
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "BtcComplectType",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 4,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcComplectType_bsdc79q",
					"labelPosition": "above",
					"control": "$PDS_BtcComplectType_bsdc79q",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 10
			},
			{
				"operation": "insert",
				"name": "addRecord_o62kmer",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcComplectType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcArchival",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcArchival_s4xmnog",
					"labelPosition": "right",
					"control": "$PDS_BtcArchival_s4xmnog",
					"visible": true,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 11
			},
			{
				"operation": "insert",
				"name": "AdditionalMultiAccessAmount",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.AdditionalMultiAccessAmount",
					"labelPosition": "auto",
					"control": "$AdditionalMultiAccessAmount",
					"readonly": "$IsAdditionalMultiAccessAmountDisabled"
				},
				"parentName": "GridContainer_ov4goef",
				"propertyName": "items",
				"index": 12
			},
			{
				"operation": "insert",
				"name": "BtcLotTerm1",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_BtcLotTerm1_t46umgm",
					"labelPosition": "above",
					"control": "$PDS_BtcLotTerm1_t46umgm"
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLotStartDateSales",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_BtcLotStartDateSales_ijycy7o",
					"labelPosition": "above",
					"control": "$PDS_BtcLotStartDateSales_ijycy7o",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcLotShop",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcLotShop_jssu319",
					"labelPosition": "above",
					"control": "$PDS_BtcLotShop_jssu319",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "addRecord_t4ic8yv",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcLotShop",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLotTerm2",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_BtcLotTerm2_az75m3a",
					"labelPosition": "above",
					"control": "$PDS_BtcLotTerm2_az75m3a",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcLotFinishDateSales",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_BtcLotFinishDateSales_hhpdq6f",
					"labelPosition": "above",
					"control": "$PDS_BtcLotFinishDateSales_hhpdq6f",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcLotSumWithDiscount",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcLotSumWithDiscount",
					"labelPosition": "above",
					"control": "$BtcLotSumWithDiscount",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcLotSum",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcLotSum",
					"labelPosition": "above",
					"control": "$BtcLotSum",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "BtcLotDiscount",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 3,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.BtcLotDiscount",
					"labelPosition": "above",
					"control": "$BtcLotDiscount",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "ProductsExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 3,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ProductsExpansionPanel_title)#",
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
				"index": 8
			},
			{
				"operation": "insert",
				"name": "GridContainer_bax72lt",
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
				"parentName": "ProductsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_xpyrzx7",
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
				"parentName": "GridContainer_bax72lt",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddBtn_6sn0bj6",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_6sn0bj6_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "BtcMainDial",
							"defaultValues": [
								{
									"attributeName": "BtcLotVNabore",
									"value": "$Id"
								}
							]
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "FlexContainer_xpyrzx7",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_o6ey4u6",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_caption)#",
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
							"dataSourceName": "GridDetail_goe3dllDS"
						}
					}
				},
				"parentName": "FlexContainer_xpyrzx7",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_ProductsExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_ProductsExpansionPanel_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_xpyrzx7",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_ProductsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "ProductsList",
							"filters": "$GridDetail_goe3dll | crt.ToCollectionFilters : 'GridDetail_goe3dll' : $GridDetail_goe3dll_SelectionState"
						}
					},
					"visible": true
				},
				"parentName": "GridDetailSettingsBtn_ProductsExpansionPanel",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_ProductsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcMainDial"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_ProductsExpansionPanel",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_rphewbk",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_rphewbk_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "GridDetailSearchFilter_rphewbk_GridDetail_goe3dll",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_goe3dll"
										]
									}
								]
							}
						],
						"from": [
							"GridDetailSearchFilter_rphewbk_SearchValue",
							"GridDetailSearchFilter_rphewbk_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_xpyrzx7",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_lfl73yo",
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
				"parentName": "ProductsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ProductsList",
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
					"items": "$GridDetail_goe3dll",
					"activeRow": "$GridDetail_goe3dll_ActiveRow",
					"selectionState": "$GridDetail_goe3dll_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_goe3dll_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_goe3dllDS_Id",
					"columns": [
						{
							"id": "e1630eb7-8d5f-bb30-356d-3bb640a0576c",
							"code": "GridDetail_goe3dllDS_BtcName",
							"caption": "#ResourceString(GridDetail_goe3dllDS_BtcName)#",
							"dataValueType": 28
						},
						{
							"id": "5f82d182-0215-6e0d-584c-908b0831693f",
							"code": "GridDetail_goe3dllDS_BtcComponentAccessCode",
							"path": "BtcComponentAccessCode",
							"caption": "#ResourceString(GridDetail_goe3dllDS_BtcComponentAccessCode)#",
							"dataValueType": 28
						},
						{
							"id": "93f6837f-2a49-7dff-d37b-1549f59b6a63",
							"code": "GridDetail_goe3dllDS_BtcPeriod",
							"path": "BtcPeriod",
							"caption": "#ResourceString(GridDetail_goe3dllDS_BtcPeriod)#",
							"dataValueType": 4,
							"width": 145
						},
						{
							"id": "1bf9fc8a-aa4d-11eb-b849-a686f1983f5c",
							"code": "GridDetail_goe3dllDS_BtcPeriodPlus",
							"path": "BtcPeriodPlus",
							"caption": "#ResourceString(GridDetail_goe3dllDS_BtcPeriodPlus)#",
							"dataValueType": 4,
							"width": 156
						},
						{
							"id": "f9c71642-f35f-5937-ad7d-bc7b01f761b9",
							"code": "GridDetail_goe3dllDS_BtcOldPrice",
							"path": "BtcOldPrice",
							"caption": "#ResourceString(GridDetail_goe3dllDS_BtcOldPrice)#",
							"dataValueType": 32,
							"width": 169.99999237060547
						},
						{
							"id": "d0d63a6c-f65c-e389-7c08-8359850ea6ba",
							"code": "GridDetail_goe3dllDS_BtcNumber",
							"path": "BtcNumber",
							"caption": "#ResourceString(GridDetail_goe3dllDS_BtcNumber)#",
							"dataValueType": 32
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_lfl73yo",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_goe3dll_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_goe3dllDS",
							"filters": "$GridDetail_goe3dll | crt.ToCollectionFilters : 'GridDetail_goe3dll' : $GridDetail_goe3dll_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_goe3dll_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "ProductsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_goe3dll_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_goe3dllDS",
							"filters": "$GridDetail_goe3dll | crt.ToCollectionFilters : 'GridDetail_goe3dll' : $GridDetail_goe3dll_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_goe3dll_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_goe3dll_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_goe3dll_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_goe3dll",
							"filters": "$GridDetail_goe3dll | crt.ToCollectionFilters : 'GridDetail_goe3dll' : $GridDetail_goe3dll_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_goe3dll_SelectionState"
						}
					}
				},
				"parentName": "ProductsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_goe3dll_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_goe3dllDS",
							"filters": "$GridDetail_goe3dll | crt.ToCollectionFilters : 'GridDetail_goe3dll' : $GridDetail_goe3dll_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_goe3dll_SelectionState"
						}
					}
				},
				"parentName": "ProductsList",
				"propertyName": "bulkActions",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "OrganizationsExpansionPanel",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 3,
						"rowSpan": 1
					},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(OrganizationsExpansionPanel_title)#",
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
				"index": 9
			},
			{
				"operation": "insert",
				"name": "GridContainer_p8tgtgp",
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
				"parentName": "OrganizationsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_q8tv889",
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
				"parentName": "GridContainer_p8tgtgp",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_byhy866",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailRefreshBtn_caption)#",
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
							"dataSourceName": "GridDetail_jid8yvoDS"
						}
					}
				},
				"parentName": "FlexContainer_q8tv889",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_OrganizationsExpansionPanel",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_OrganizationsExpansionPanel_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_q8tv889",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_OrganizationsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "OrganizationsList",
							"filters": "$GridDetail_jid8yvo | crt.ToCollectionFilters : 'GridDetail_jid8yvo' : $GridDetail_jid8yvo_SelectionState"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_OrganizationsExpansionPanel",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_OrganizationsExpansionPanel",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "BtcLotOrganization"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_OrganizationsExpansionPanel",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "SearchFilter_OrganizationsExpansionPanel",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(SearchFilter_OrganizationsExpansionPanel_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "SearchFilter_OrganizationsExpansionPanel_GridDetail_jid8yvo",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_jid8yvo"
										]
									}
								]
							}
						],
						"from": [
							"SearchFilter_OrganizationsExpansionPanel_SearchValue",
							"SearchFilter_OrganizationsExpansionPanel_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_q8tv889",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridContainer_tdpxxnj",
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
				"parentName": "OrganizationsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "OrganizationsList",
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
						}
					},
					"items": "$GridDetail_jid8yvo",
					"activeRow": "$GridDetail_jid8yvo_ActiveRow",
					"selectionState": "$GridDetail_jid8yvo_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_jid8yvo_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_jid8yvoDS_Id",
					"columns": [
						{
							"id": "58d26931-fd73-7191-29a2-0829ff608ed3",
							"code": "GridDetail_jid8yvoDS_BtcOrganization",
							"path": "BtcOrganization",
							"caption": "#ResourceString(GridDetail_jid8yvoDS_BtcOrganization)#",
							"dataValueType": 10,
							"referenceSchemaName": "Account",
							"width": 497
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_tdpxxnj",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_jid8yvo_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_jid8yvoDS",
							"filters": "$GridDetail_jid8yvo | crt.ToCollectionFilters : 'GridDetail_jid8yvo' : $GridDetail_jid8yvo_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_jid8yvo_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "OrganizationsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_jid8yvo_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_jid8yvoDS",
							"filters": "$GridDetail_jid8yvo | crt.ToCollectionFilters : 'GridDetail_jid8yvo' : $GridDetail_jid8yvo_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_jid8yvo_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_jid8yvo_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_jid8yvo_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_jid8yvo",
							"filters": "$GridDetail_jid8yvo | crt.ToCollectionFilters : 'GridDetail_jid8yvo' : $GridDetail_jid8yvo_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_jid8yvo_SelectionState"
						}
					}
				},
				"parentName": "OrganizationsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_jid8yvo_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_jid8yvoDS",
							"filters": "$GridDetail_jid8yvo | crt.ToCollectionFilters : 'GridDetail_jid8yvo' : $GridDetail_jid8yvo_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_jid8yvo_SelectionState"
						}
					}
				},
				"parentName": "OrganizationsList",
				"propertyName": "bulkActions",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "SalesTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(SalesTab_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_924z3zo",
				"values": {
					"type": "crt.GridContainer",
					"items": [],
					"rows": "minmax(32px, max-content)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": 0
					}
				},
				"parentName": "SalesTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcActionType",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcActionType_50ft6jb",
					"labelPosition": "above",
					"control": "$PDS_BtcActionType_50ft6jb",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainer_924z3zo",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_osg4fe7",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcActionType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcActionTerm",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcActionTerm_6i18t81",
					"labelPosition": "above",
					"control": "$PDS_BtcActionTerm_6i18t81",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_924z3zo",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "addRecord_pqqk576",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "BtcActionTerm",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLotFinishDatePayment2",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_BtcLotFinishDatePayment2_y3ecxme",
					"labelPosition": "above",
					"control": "$PDS_BtcLotFinishDatePayment2_y3ecxme",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_924z3zo",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcLotFinishDatePaymentGP2",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_BtcLotFinishDatePaymentGP2_ioakv5b",
					"labelPosition": "above",
					"control": "$PDS_BtcLotFinishDatePaymentGP2_ioakv5b",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_924z3zo",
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
					"BtcLotName": {
						"modelConfig": {
							"path": "PDS.BtcLotName"
						}
					},
					"PDS_BtcLotName_xrhqtfu": {
						"modelConfig": {
							"path": "PDS.BtcLotName"
						}
					},
					"PDS_CreatedOn_rsna1by": {
						"modelConfig": {
							"path": "PDS.CreatedOn"
						}
					},
					"PDS_BtcLotResponsible_7kcqan4": {
						"modelConfig": {
							"path": "PDS.BtcLotResponsible"
						}
					},
					"BtcLotNakaz": {
						"modelConfig": {
							"path": "PDS.BtcLotNakaz"
						}
					},
					"BtcOrderStage": {
						"modelConfig": {
							"path": "PDS.BtcOrderStage"
						}
					},
					"PDS_BtcPriceList_u046st5": {
						"modelConfig": {
							"path": "PDS.BtcPriceList"
						}
					},
					"PDS_BtcSubscribeShop_1ofs1ew": {
						"modelConfig": {
							"path": "PDS.BtcSubscribeShop"
						}
					},
					"BtcLotType": {
						"modelConfig": {
							"path": "PDS.BtcLotType"
						}
					},
					"PDS_BtcCoolShop_pmuamhl": {
						"modelConfig": {
							"path": "PDS.BtcCoolShop"
						}
					},
					"PDS_BtcSet_kvllz2i": {
						"modelConfig": {
							"path": "PDS.BtcSet"
						}
					},
					"PDS_BtcArchival_s4xmnog": {
						"modelConfig": {
							"path": "PDS.BtcArchival"
						}
					},
					"PDS_BtcLotTerm1_t46umgm": {
						"modelConfig": {
							"path": "PDS.BtcLotTerm1"
						}
					},
					"PDS_BtcLotTerm2_az75m3a": {
						"modelConfig": {
							"path": "PDS.BtcLotTerm2"
						}
					},
					"BtcLotSum": {
						"modelConfig": {
							"path": "PDS.BtcLotSum"
						},
						"validators": {
							"MinZeroValidator": {
								"type": "crt.Min",
								"params": {
									"min": 0
								}
							}
						}
					},
					"PDS_BtcLotStartDateSales_ijycy7o": {
						"modelConfig": {
							"path": "PDS.BtcLotStartDateSales"
						}
					},
					"PDS_BtcLotFinishDateSales_hhpdq6f": {
						"modelConfig": {
							"path": "PDS.BtcLotFinishDateSales"
						}
					},
					"BtcLotDiscount": {
						"modelConfig": {
							"path": "PDS.BtcLotDiscount"
						},
						"validators": {
							"MinZeroValidator": {
								"type": "crt.Min",
								"params": {
									"min": 0
								}
							}
						}
					},
					"PDS_BtcLotShop_jssu319": {
						"modelConfig": {
							"path": "PDS.BtcLotShop"
						}
					},
					"BtcLotSumWithDiscount": {
						"modelConfig": {
							"path": "PDS.BtcLotSumWithDiscount"
						},
						"validators": {
							"MinZeroValidator": {
								"type": "crt.Min",
								"params": {
									"min": 0
								}
							}
						}
					},
					"GridDetail_goe3dll": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_goe3dllDS",
							"filterAttributes": [
								{
									"name": "GridDetailSearchFilter_rphewbk_GridDetail_goe3dll",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_goe3dllDS_BtcName": {
									"modelConfig": {
										"path": "GridDetail_goe3dllDS.BtcName"
									}
								},
								"GridDetail_goe3dllDS_BtcComponentAccessCode": {
									"modelConfig": {
										"path": "GridDetail_goe3dllDS.BtcComponentAccessCode"
									}
								},
								"GridDetail_goe3dllDS_BtcPeriod": {
									"modelConfig": {
										"path": "GridDetail_goe3dllDS.BtcPeriod"
									}
								},
								"GridDetail_goe3dllDS_BtcPeriodPlus": {
									"modelConfig": {
										"path": "GridDetail_goe3dllDS.BtcPeriodPlus"
									}
								},
								"GridDetail_goe3dllDS_BtcOldPrice": {
									"modelConfig": {
										"path": "GridDetail_goe3dllDS.BtcOldPrice"
									}
								},
								"GridDetail_goe3dllDS_BtcNumber": {
									"modelConfig": {
										"path": "GridDetail_goe3dllDS.BtcNumber"
									}
								},
								"GridDetail_goe3dllDS_Id": {
									"modelConfig": {
										"path": "GridDetail_goe3dllDS.Id"
									}
								}
							}
						}
					},
					"GridDetail_jid8yvo": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_jid8yvoDS",
							"filterAttributes": [
								{
									"name": "SearchFilter_OrganizationsExpansionPanel_GridDetail_jid8yvo",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_jid8yvoDS_BtcOrganization": {
									"modelConfig": {
										"path": "GridDetail_jid8yvoDS.BtcOrganization"
									}
								},
								"GridDetail_jid8yvoDS_Id": {
									"modelConfig": {
										"path": "GridDetail_jid8yvoDS.Id"
									}
								}
							}
						}
					},
					"PDS_BtcActionType_50ft6jb": {
						"modelConfig": {
							"path": "PDS.BtcActionType"
						}
					},
					"PDS_BtcLotFinishDatePayment2_y3ecxme": {
						"modelConfig": {
							"path": "PDS.BtcLotFinishDatePayment2"
						}
					},
					"PDS_BtcActionTerm_6i18t81": {
						"modelConfig": {
							"path": "PDS.BtcActionTerm"
						}
					},
					"PDS_BtcLotFinishDatePaymentGP2_ioakv5b": {
						"modelConfig": {
							"path": "PDS.BtcLotFinishDatePaymentGP2"
						}
					},
					"PDS_BtcComplectType_bsdc79q": {
						"modelConfig": {
							"path": "PDS.BtcComplectType"
						}
					},
					"BtcLotNakaz_BtcOrderStage": {
						"modelConfig": {
							"path": "PDS.BtcLotNakaz_BtcOrderStage"
						}
					},
					"BtcLotNakaz_BtcPriceType": {
						"modelConfig": {
							"path": "PDS.BtcLotNakaz_BtcPriceType"
						}
					},
					"IsCurrentUserAdmin": {
						"modelConfig": {
							"path": "PageParameters.IsCurrentUserAdmin"
						}
					},
					"LockAllFields": {
						"modelConfig": {
							"path": "PageParameters.LockAllFields"
						}
					},
					"CanEditSpecialFieldsLot": {
						"modelConfig": {
							"path": "PageParameters.CanEditSpecialFieldsLot"
						}
					},
					"AdditionalMultiAccessAmount": {
						"modelConfig": {
							"path": "PDS.AdditionalMultiAccessAmount"
						},
						"validators": {
							"AdditionalMultiAccessAmountValidator": {
								"type": "edl.AdditionalMultiAccessAmountValidator",
								"params": {
									"message": "#ResourceString(InvalidAdditionalMultiAccessAmountLength)#"
								}
							}
						}
					},
					"IsAdditionalMultiAccessAmountDisabled": {
						"value": false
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
						"GridDetail_goe3dllDS": [
							{
								"attributePath": "BtcLotVNabore",
								"relationPath": "PDS.Id"
							}
						],
						"GridDetail_jid8yvoDS": [
							{
								"attributePath": "BtcBtcLot",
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
							"entitySchemaName": "BtcLot",
							"attributes": {
								"BtcLotNakaz_BtcOrderStage": {
									"path": "BtcLotNakaz.BtcOrderStage",
									"type": "ForwardReference"
								},
								"BtcLotNakaz_BtcPriceType": {
									"path": "BtcLotNakaz.BtcPriceType",
									"type": "ForwardReference"
								}
							}
						},
						"scope": "page"
					},
					"GridDetail_goe3dllDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcMainDial",
							"attributes": {
								"BtcName": {
									"path": "BtcName"
								},
								"BtcComponentAccessCode": {
									"path": "BtcComponentAccessCode"
								},
								"BtcPeriod": {
									"path": "BtcPeriod"
								},
								"BtcPeriodPlus": {
									"path": "BtcPeriodPlus"
								},
								"BtcOldPrice": {
									"path": "BtcOldPrice"
								},
								"BtcNumber": {
									"path": "BtcNumber"
								}
							}
						}
					},
					"GridDetail_jid8yvoDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "BtcLotOrganization",
							"attributes": {
								"BtcOrganization": {
									"path": "BtcOrganization"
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
					"entitySchemaName": "BtcLotFile"
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.EdlLots_FormPage()
			/*{
				request: "crt.HandleViewModelResumeRequest",
				handler: async(request, next) => {
					await next.handle(request);
					
					const isUserInRoleAdminOrAnalyticOrBillingManager = /*Terrasoft.SysValue.CURRENT_USER.roles.some(x => [
							expertus.db.const.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
							expertus.db.const.SYS_ADMIN_UNIT.BILLING_MANAGER,
							expertus.db.const.SYS_ADMIN_UNIT.ANALYST
						].includes(x));

					const nakaz = await request.$context.BtcLotNakaz;
					const orderStage = await request.$context.BtcOrderStage;
					
					request.$context.LockAllFields = !!nakaz &&
						!isUserInRoleAdminOrAnalyticOrBillingManager &&
						orderStage?.value !== '9d70fc9e-41f7-4f22-bcf3-e771c3b3132e' &&
						orderStage?.value !== 'b186144e-f74a-4140-8965-e5a74f666834';
					
					debugger;
				}
			}*/
		/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/expertus.ui.validators.EdlLots_FormPage_Validators()/**SCHEMA_VALIDATORS*/
	};
});