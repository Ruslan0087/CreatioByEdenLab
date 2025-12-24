define("Products_FormPage", /**SCHEMA_DEPS*/["@creatio-devkit/common", "@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(devkit, expertus)/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"name": "SideAreaProfileContainer",
				"values": {
					"alignItems": "stretch"
				}
			},
			{
				"operation": "merge",
				"name": "ImageContainer",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 4
					},
					"alignItems": "stretch"
				}
			},
			{
				"operation": "merge",
				"name": "Image",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 4
					},
					"size": "extra-large",
					"readonly": false
				}
			},
			{
				"operation": "remove",
				"name": "PriceFlexContainer"
			},
			{
				"operation": "remove",
				"name": "Price"
			},
			{
				"operation": "merge",
				"name": "Currency",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"labelPosition": "above",
					"readonly": false
				}
			},
			{
				"operation": "move",
				"name": "Currency",
				"parentName": "GridContainer_kzad5fx",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "merge",
				"name": "Name",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "merge",
				"name": "Code",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 9,
						"colSpan": 1,
						"rowSpan": 1
					},
					"label": "$Resources.Strings.Code",
					"control": "$Code",
					"visible": false,
					"readonly": true,
					"placeholder": ""
				}
			},
			{
				"operation": "remove",
				"name": "Type"
			},
			{
				"operation": "merge",
				"name": "Category",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 6,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "move",
				"name": "Category",
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "remove",
				"name": "Owner"
			},
			{
				"operation": "remove",
				"name": "addRecord_iqfhsij"
			},
			{
				"operation": "remove",
				"name": "Tax"
			},
			{
				"operation": "remove",
				"name": "Inactive"
			},
			{
				"operation": "move",
				"name": "GeneralInfoTabContainer",
				"parentName": "HeaderGridContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "merge",
				"name": "GeneralInfoTabContainer",
				"values": {
					"alignItems": "stretch",
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					}
				}
			},
			{
				"operation": "remove",
				"name": "Link"
			},
			{
				"operation": "remove",
				"name": "ShortDescription"
			},
			{
				"operation": "remove",
				"name": "Benefits"
			},
			{
				"operation": "remove",
				"name": "Notes"
			},
			{
				"operation": "merge",
				"name": "UnitsExpansionPanel",
				"values": {
					"toggleType": "material",
					"visible": "$IsCanAddNewUnit",
					"alignItems": "stretch",
					"layoutConfig": {}
				}
			},
			{
				"operation": "move",
				"name": "UnitsExpansionPanel",
				"parentName": "FlexContainer_x0mmt5o",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "remove",
				"name": "UnitsToolsContainer",
				"properties": [
					"alignItems"
				]
			},
			{
				"operation": "remove",
				"name": "ProductUnitListSettingsButton"
			},
			{
				"operation": "remove",
				"name": "ProductUnitListExportDataButton"
			},
			{
				"operation": "remove",
				"name": "ProductUnitListImportDataButton"
			},
			{
				"operation": "remove",
				"name": "ProductUnitListSearchFilter"
			},
			{
				"operation": "remove",
				"name": "ProductUnitListGridContainer"
			},
			{
				"operation": "merge",
				"name": "ProductUnitList",
				"values": {
					"columns": [
						{
							"id": "6722d364-3b3f-36ca-73da-6b2184ceebef",
							"code": "GridDetail_snzncmyDS_Unit",
							"path": "Unit",
							"caption": "#ResourceString(GridDetail_snzncmyDS_Unit)#",
							"dataValueType": 10,
							"referenceSchemaName": "Unit",
							"width": 311.9921875
						},
						{
							"id": "dd9776b4-cb41-d363-cced-9735d643d8e6",
							"code": "GridDetail_snzncmyDS_IsBase",
							"path": "IsBase",
							"caption": "#ResourceString(GridDetail_snzncmyDS_IsBase)#",
							"dataValueType": 12,
							"width": 142
						},
						{
							"id": "ec27616a-2c8e-e6c9-64a4-78c4f26c8d6e",
							"code": "GridDetail_snzncmyDS_NumberOfBaseUnits",
							"path": "NumberOfBaseUnits",
							"caption": "#ResourceString(GridDetail_snzncmyDS_NumberOfBaseUnits)#",
							"dataValueType": 33,
							"width": 246.9957275390625
						}
					],
					"features": {
						"rows": {
							"numeration": false
						},
						"editable": {
							"enable": true,
							"floatingEditPanel": false
						}
					}
				}
			},
			{
				"operation": "move",
				"name": "ProductUnitList",
				"parentName": "GridContainer_wn2emq0",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "remove",
				"name": "PricesTab"
			},
			{
				"operation": "remove",
				"name": "PricesExpansionPanel"
			},
			{
				"operation": "remove",
				"name": "PricesToolsContainer"
			},
			{
				"operation": "remove",
				"name": "PricesToolsFlexContainer"
			},
			{
				"operation": "remove",
				"name": "ProductPriceListRefreshButton"
			},
			{
				"operation": "remove",
				"name": "ProductPriceListSettingsButton"
			},
			{
				"operation": "remove",
				"name": "ProductPriceListExportDataButton"
			},
			{
				"operation": "remove",
				"name": "ProductPriceListImportDataButton"
			},
			{
				"operation": "remove",
				"name": "ProductPriceListSearchFilter"
			},
			{
				"operation": "remove",
				"name": "ProductPriceListGridContainer"
			},
			{
				"operation": "remove",
				"name": "ProductPriceList"
			},
			{
				"operation": "remove",
				"name": "AvailabilityExpansionPanel"
			},
			{
				"operation": "remove",
				"name": "AvailabilityToolsContainer"
			},
			{
				"operation": "remove",
				"name": "AvailabilityToolsFlexContainer"
			},
			{
				"operation": "remove",
				"name": "ProductInStockRefreshButton"
			},
			{
				"operation": "remove",
				"name": "ProductInStockListSettingsButton"
			},
			{
				"operation": "remove",
				"name": "ProductInStockListExportDataButton"
			},
			{
				"operation": "remove",
				"name": "ProductInStockListImportDataButton"
			},
			{
				"operation": "remove",
				"name": "ProductInStockListSearchFilter"
			},
			{
				"operation": "remove",
				"name": "AvailabilityListGridContainer"
			},
			{
				"operation": "remove",
				"name": "AvailabilityList"
			},
			{
				"operation": "remove",
				"name": "GridDetail_u3flige_AddTagsBulkAction"
			},
			{
				"operation": "remove",
				"name": "GridDetail_u3flige_RemoveTagsBulkAction"
			},
			{
				"operation": "remove",
				"name": "GridDetail_u3flige_ExportToExcelBulkAction"
			},
			{
				"operation": "remove",
				"name": "GridDetail_u3flige_DeleteBulkAction"
			},
			{
				"operation": "insert",
				"name": "URL",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 7,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.WebInput",
					"multiline": false,
					"label": "$Resources.Strings.URL",
					"labelPosition": "above",
					"control": "$URL"
				},
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcGuid1C",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 8,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcGuid1C_pz2lrxq",
					"labelPosition": "above",
					"control": "$PDS_BtcGuid1C_pz2lrxq"
				},
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "MultiAccess",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 10,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.MultiAccess",
					"labelPosition": "auto",
					"control": "$MultiAccess",
					"visible": false,
					"readonly": "$IsMultiAccessDisabled",
					"placeholder": "",
					"tooltip": "",
				},
				"parentName": "SideAreaProfileContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "HeaderGridContainer",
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
				"name": "FlexContainer_6sr5zob",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.FlexContainer",
					"direction": "column",
					"items": [],
					"fitContent": true
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcMainProductType",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcMainProductType_gpeqe8v",
					"labelPosition": "above",
					"control": "$PDS_BtcMainProductType_gpeqe8v",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_6sr5zob",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_tuqfe29",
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
				"parentName": "BtcMainProductType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "EdlShortName",
				"values": {
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_EdlShortName_n8x536l",
					"labelPosition": "above",
					"control": "$PDS_EdlShortName_n8x536l",
					"visible": false,
					"readonly": true,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_6sr5zob",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcOperatorDemo",
				"values": {
					"layoutConfig": {},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcOperatorDemo_q8g86gf",
					"labelPosition": "right",
					"control": "$PDS_BtcOperatorDemo_q8g86gf",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_6sr5zob",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcMainProductCode",
				"values": {
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.BtcMainProductCode",
					"labelPosition": "above",
					"control": "$BtcMainProductCode",
					"visible": false,
					"readonly": true,
					"placeholder": "",
					"tooltip": "",
					"layoutConfig": {}
				},
				"parentName": "FlexContainer_6sr5zob",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcSeminarDate",
				"values": {
					"type": "crt.DateTimePicker",
					"pickerType": "date",
					"label": "$Resources.Strings.PDS_BtcSeminarDate_jw04oum",
					"labelPosition": "above",
					"control": "$PDS_BtcSeminarDate_jw04oum",
					"visible": "$IsSeminarDateVisible",
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_6sr5zob",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "FlexContainer_7sf7eds",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.FlexContainer",
					"direction": "column",
					"items": [],
					"fitContent": true
				},
				"parentName": "GeneralInfoTabContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcGoods",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcGoods_wgn8z1p",
					"labelPosition": "above",
					"control": "$PDS_BtcGoods_wgn8z1p",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_7sf7eds",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_4w1jfzb",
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
				"parentName": "BtcGoods",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcClientDemo",
				"values": {
					"layoutConfig": {},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.PDS_BtcClientDemo_4ohsdra",
					"labelPosition": "right",
					"control": "$PDS_BtcClientDemo_4ohsdra",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_7sf7eds",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "EdlProgramStatus",
				"values": {
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_EdlProgramStatus_d6cx9pu",
					"labelPosition": "above",
					"control": "$PDS_EdlProgramStatus_d6cx9pu",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "FlexContainer_7sf7eds",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "addRecord_dcwsyvw",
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
				"parentName": "EdlProgramStatus",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GeneralInfoTabGrid",
				"values": {
					"type": "crt.GridContainer",
					"columns": [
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
				"parentName": "GeneralInfoTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_x0mmt5o",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.FlexContainer",
					"direction": "column",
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
					"gap": "none",
					"wrap": "nowrap"
				},
				"parentName": "GeneralInfoTabGrid",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "SpecificationsExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(SpecificationsExpansionPanel_title)#",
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
					"layoutConfig": {},
					"visible": false,
					"alignItems": "stretch"
				},
				"parentName": "FlexContainer_x0mmt5o",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_40sduc1",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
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
				"parentName": "SpecificationsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_iyj94yr",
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
				"parentName": "GridContainer_40sduc1",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_6p2n1uq",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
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
				"parentName": "SpecificationsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcMainProduct2",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcMainProduct2",
					"labelPosition": "above",
					"control": "$BtcMainProduct2",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainer_6p2n1uq",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_e87n9ea",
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
				"parentName": "BtcMainProduct2",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcFormatProduct",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcFormatProduct",
					"labelPosition": "auto",
					"control": "$BtcFormatProduct",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainer_6p2n1uq",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "addRecord_ow5p1ob",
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
				"parentName": "BtcFormatProduct",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_iwhc9ho",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 2
					},
					"type": "crt.FlexContainer",
					"direction": "column",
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
					"wrap": "nowrap"
				},
				"parentName": "GridContainer_6p2n1uq",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcLimitUcd",
				"values": {
					"layoutConfig": {},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcLimitUcd_wd7z7ew",
					"labelPosition": "above",
					"control": "$PDS_BtcLimitUcd_wd7z7ew",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": "#ResourceString(BtcLimitUcd_tooltip)#"
				},
				"parentName": "FlexContainer_iwhc9ho",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLimitClientUcd",
				"values": {
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcLimitClientUcd_6z6ddb7",
					"labelPosition": "above",
					"control": "$PDS_BtcLimitClientUcd_6z6ddb7",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": "#ResourceString(BtcLimitClientUcd_tooltip)#"
				},
				"parentName": "FlexContainer_iwhc9ho",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "FlexContainer_n2di99x",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.FlexContainer",
					"direction": "column",
					"items": [],
					"fitContent": true
				},
				"parentName": "GridContainer_6p2n1uq",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcPeriodUcd",
				"values": {
					"layoutConfig": {},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcPeriodUcd_et2g6ob",
					"labelPosition": "above",
					"control": "$PDS_BtcPeriodUcd_et2g6ob",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": "#ResourceString(BtcPeriodUcd_tooltip)#"
				},
				"parentName": "FlexContainer_n2di99x",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcPeriodClientUcd",
				"values": {
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcPeriodClientUcd_mnq07fx",
					"labelPosition": "above",
					"control": "$PDS_BtcPeriodClientUcd_mnq07fx",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": "#ResourceString(BtcPeriodClientUcd_tooltip)#"
				},
				"parentName": "FlexContainer_n2di99x",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "FlexContainer_lkekrbi",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.FlexContainer",
					"direction": "column",
					"items": [],
					"fitContent": true
				},
				"parentName": "GridContainer_6p2n1uq",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcPeriodOperatorDD",
				"values": {
					"layoutConfig": {},
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcPeriodOperatorDD_dx9x43k",
					"labelPosition": "above",
					"control": "$PDS_BtcPeriodOperatorDD_dx9x43k",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": "#ResourceString(BtcPeriodOperatorDD_tooltip)#"
				},
				"parentName": "FlexContainer_lkekrbi",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcPeriodClientDD",
				"values": {
					"type": "crt.NumberInput",
					"label": "$Resources.Strings.PDS_BtcPeriodClientDD_kbierx1",
					"labelPosition": "above",
					"control": "$PDS_BtcPeriodClientDD_kbierx1",
					"visible": false,
					"readonly": false,
					"placeholder": "",
					"tooltip": "#ResourceString(BtcPeriodClientDD_tooltip)#"
				},
				"parentName": "FlexContainer_lkekrbi",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "SpecificationsForNomenclatureExpansionPanel",
				"values": {
					"layoutConfig": {},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(SpecificationsForNomenclatureExpansionPanel_title)#",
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
					"visible": false,
					"alignItems": "stretch"
				},
				"parentName": "FlexContainer_x0mmt5o",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_9w3qqqo",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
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
				"parentName": "SpecificationsForNomenclatureExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_jriaob6",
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
				"parentName": "GridContainer_9w3qqqo",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_kzad5fx",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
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
				"parentName": "SpecificationsForNomenclatureExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcLeadProduct",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.BtcLeadProduct",
					"labelPosition": "above",
					"control": "$BtcLeadProduct",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainer_kzad5fx",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_iadqr56",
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
				"parentName": "BtcLeadProduct",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcNomenclatureCode",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 1,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.PDS_BtcNomenclatureCode_gxvexf5",
					"labelPosition": "above",
					"control": "$PDS_BtcNomenclatureCode_gxvexf5",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_kzad5fx",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcProductType",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcProductType_ll0fwiy",
					"labelPosition": "above",
					"control": "$PDS_BtcProductType_ll0fwiy",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_kzad5fx",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "addRecord_iqzqc8k",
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
				"parentName": "BtcProductType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Unit",
				"values": {
					"layoutConfig": {
						"column": 2,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_Unit_vs2sg2u",
					"labelPosition": "above",
					"control": "$PDS_Unit_vs2sg2u",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "GridContainer_kzad5fx",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "addRecord_cj6rah5",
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
				"parentName": "Unit",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcVAT",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 2,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.PDS_BtcVAT_xjk1hdd",
					"labelPosition": "above",
					"control": "$PDS_BtcVAT_xjk1hdd",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "GridContainer_kzad5fx",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "addRecord_y81elk6",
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
				"parentName": "BtcVAT",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_wn2emq0",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": []
				},
				"parentName": "UnitsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "UnitsNoAddExpansionPanel",
				"values": {
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(UnitsNoAddExpansionPanel_title)#",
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
					"visible": "$IsCanNotAddNewUnit",
					"alignItems": "stretch",
					"layoutConfig": {}
				},
				"parentName": "FlexContainer_x0mmt5o",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_uxubcor",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
					"visible": true,
					"color": "transparent",
					"borderRadius": "none",
					"padding": {
						"top": "none",
						"right": "none",
						"bottom": "none",
						"left": "none"
					}
				},
				"parentName": "UnitsNoAddExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_ml98nmg",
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
				"parentName": "GridContainer_uxubcor",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ProductUnitNoAddListRefreshButton",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(ProductUnitNoAddListRefreshButton_caption)#",
					"icon": "reload-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.LoadDataRequest",
						"params": {
							"config": {
								"loadType": "reload",
								"useLastLoadParameters": true
							},
							"dataSourceName": "GridDetail_snzncmyDS"
						}
					},
					"visible": true,
					"clickMode": "default"
				},
				"parentName": "FlexContainer_ml98nmg",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_jjned1a",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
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
				"parentName": "UnitsNoAddExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ProductUnitListNoAdd",
				"values": {
					"type": "crt.DataGrid",
					"layoutConfig": {
						"colSpan": 2,
						"column": 1,
						"row": 1,
						"rowSpan": 6
					},
					"items": "$DataGrid_0ykadyu",
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "DataGrid_0ykadyuDS_Id",
					"columns": [
						{
							"id": "c555b8f5-560d-bb69-1621-bf0c5502e69c",
							"code": "DataGrid_0ykadyuDS_Unit",
							"path": "Unit",
							"caption": "#ResourceString(DataGrid_0ykadyuDS_Unit)#",
							"dataValueType": 10,
							"referenceSchemaName": "Unit",
							"width": 311.9921875
						},
						{
							"id": "03e626bb-e3f2-491e-5e43-dbc70904620d",
							"code": "DataGrid_0ykadyuDS_IsBase",
							"path": "IsBase",
							"caption": "#ResourceString(DataGrid_0ykadyuDS_IsBase)#",
							"dataValueType": 12,
							"width": 142
						},
						{
							"id": "d6d95ddd-f97d-512c-7f3e-0d74de5da4bb",
							"code": "DataGrid_0ykadyuDS_NumberOfBaseUnits",
							"path": "NumberOfBaseUnits",
							"caption": "#ResourceString(DataGrid_0ykadyuDS_NumberOfBaseUnits)#",
							"dataValueType": 33,
							"width": 246.9957275390625
						}
					],
					"features": {
						"rows": {
							"numeration": false
						},
						"editable": {
							"enable": true,
							"itemsCreation": false,
							"floatingEditPanel": false
						}
					},
					"activeRow": "$DataGrid_0ykadyu_ActiveRow",
					"selectionState": "$DataGrid_0ykadyu_SelectionState",
					"_selectionOptions": {
						"attribute": "DataGrid_0ykadyu_SelectionState"
					},
					"bulkActions": []
				},
				"parentName": "GridContainer_jjned1a",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DataGrid_0ykadyu_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "DataGrid_0ykadyuDS",
							"filters": "$DataGrid_0ykadyu | crt.ToCollectionFilters : 'DataGrid_0ykadyu' : $DataGrid_0ykadyu_SelectionState | crt.SkipIfSelectionEmpty : $DataGrid_0ykadyu_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "ProductUnitListNoAdd",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DataGrid_0ykadyu_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "DataGrid_0ykadyuDS",
							"filters": "$DataGrid_0ykadyu | crt.ToCollectionFilters : 'DataGrid_0ykadyu' : $DataGrid_0ykadyu_SelectionState | crt.SkipIfSelectionEmpty : $DataGrid_0ykadyu_SelectionState"
						}
					}
				},
				"parentName": "DataGrid_0ykadyu_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "DataGrid_0ykadyu_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "DataGrid_0ykadyu",
							"filters": "$DataGrid_0ykadyu | crt.ToCollectionFilters : 'DataGrid_0ykadyu' : $DataGrid_0ykadyu_SelectionState | crt.SkipIfSelectionEmpty : $DataGrid_0ykadyu_SelectionState"
						}
					}
				},
				"parentName": "ProductUnitListNoAdd",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "DataGrid_0ykadyu_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалення",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "DataGrid_0ykadyuDS",
							"filters": "$DataGrid_0ykadyu | crt.ToCollectionFilters : 'DataGrid_0ykadyu' : $DataGrid_0ykadyu_SelectionState | crt.SkipIfSelectionEmpty : $DataGrid_0ykadyu_SelectionState"
						}
					}
				},
				"parentName": "ProductUnitListNoAdd",
				"propertyName": "bulkActions",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ProductVersionsExpansionPanel",
				"values": {
					"layoutConfig": {},
					"type": "crt.ExpansionPanel",
					"tools": [],
					"items": [],
					"title": "#ResourceString(ProductVersionsExpansionPanel_title)#",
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
					"visible": false,
					"alignItems": "stretch"
				},
				"parentName": "FlexContainer_x0mmt5o",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "GridContainer_qw0dwjh",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 24px)",
					"columns": [
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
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
				"parentName": "ProductVersionsExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_mcnql7g",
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
				"parentName": "GridContainer_qw0dwjh",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddBtn_ydxbcas",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "Product",
							"defaultValues": [
								{
									"attributeName": "BtcMainProduct2",
									"value": "$Id"
								},
								{
									"attributeName": "Category",
									"value": "7229bf8d-54c3-4a72-b42f-603da45f05e3"
								}
							]
						}
					}
				},
				"parentName": "FlexContainer_mcnql7g",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_twmp7pp",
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
							"dataSourceName": "GridDetail_ooe7mj5DS"
						}
					}
				},
				"parentName": "FlexContainer_mcnql7g",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_vl3maq7",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_mcnql7g",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_k1oyqzf",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "ProductVersionsList",
							"filters": "$GridDetail_ooe7mj5 | crt.ToCollectionFilters : 'GridDetail_ooe7mj5' : $GridDetail_ooe7mj5_SelectionState"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_vl3maq7",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_746dlam",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Product"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_vl3maq7",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_snp0nyp",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "GridDetailSearchFilter_snp0nyp_GridDetail_ooe7mj5",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_ooe7mj5"
										]
									}
								]
							}
						],
						"from": [
							"GridDetailSearchFilter_snp0nyp_SearchValue",
							"GridDetailSearchFilter_snp0nyp_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_mcnql7g",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_8yfmqa9",
				"values": {
					"type": "crt.GridContainer",
					"rows": "minmax(max-content, 32px)",
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"gap": {
						"columnGap": "large",
						"rowGap": "none"
					},
					"styles": {
						"overflow-x": "hidden"
					},
					"items": [],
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
				"parentName": "ProductVersionsExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "ProductVersionsList",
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
					"items": "$GridDetail_ooe7mj5",
					"activeRow": "$GridDetail_ooe7mj5_ActiveRow",
					"selectionState": "$GridDetail_ooe7mj5_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_ooe7mj5_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_ooe7mj5DS_Id",
					"columns": [
						{
							"id": "61ac3a05-3759-cb72-3074-493e11997528",
							"code": "GridDetail_ooe7mj5DS_Name",
							"caption": "#ResourceString(GridDetail_ooe7mj5DS_Name)#",
							"dataValueType": 28
						},
						{
							"id": "22116c92-452e-8027-3b2a-c1b53926346b",
							"code": "GridDetail_ooe7mj5DS_Code",
							"path": "Code",
							"caption": "#ResourceString(GridDetail_ooe7mj5DS_Code)#",
							"dataValueType": 27,
							"width": 189.99998474121094
						},
						{
							"id": "e7a04d0c-2970-1a4a-2b7f-9afbfb4e3964",
							"code": "GridDetail_ooe7mj5DS_Unit",
							"path": "Unit",
							"caption": "#ResourceString(GridDetail_ooe7mj5DS_Unit)#",
							"dataValueType": 10,
							"referenceSchemaName": "Unit"
						},
						{
							"id": "8901c04b-2e70-6244-dff1-3d15f5f90453",
							"code": "GridDetail_ooe7mj5DS_Currency",
							"path": "Currency",
							"caption": "#ResourceString(GridDetail_ooe7mj5DS_Currency)#",
							"dataValueType": 10,
							"referenceSchemaName": "Currency"
						},
						{
							"id": "0fe653a3-0211-e7d7-f2bc-a151442870e4",
							"code": "GridDetail_ooe7mj5DS_Price",
							"path": "Price",
							"caption": "#ResourceString(GridDetail_ooe7mj5DS_Price)#",
							"dataValueType": 6,
							"width": 157.99999237060547
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_8yfmqa9",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_ooe7mj5_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_ooe7mj5DS",
							"filters": "$GridDetail_ooe7mj5 | crt.ToCollectionFilters : 'GridDetail_ooe7mj5' : $GridDetail_ooe7mj5_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_ooe7mj5_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "ProductVersionsList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_ooe7mj5_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_ooe7mj5DS",
							"filters": "$GridDetail_ooe7mj5 | crt.ToCollectionFilters : 'GridDetail_ooe7mj5' : $GridDetail_ooe7mj5_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_ooe7mj5_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_ooe7mj5_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_ooe7mj5_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_ooe7mj5",
							"filters": "$GridDetail_ooe7mj5 | crt.ToCollectionFilters : 'GridDetail_ooe7mj5' : $GridDetail_ooe7mj5_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_ooe7mj5_SelectionState"
						}
					}
				},
				"parentName": "ProductVersionsList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_ooe7mj5_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_ooe7mj5DS",
							"filters": "$GridDetail_ooe7mj5 | crt.ToCollectionFilters : 'GridDetail_ooe7mj5' : $GridDetail_ooe7mj5_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_ooe7mj5_SelectionState"
						}
					}
				},
				"parentName": "ProductVersionsList",
				"propertyName": "bulkActions",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "NomenclatureTab",
				"values": {
					"type": "crt.TabContainer",
					"items": [],
					"caption": "#ResourceString(NomenclatureTab_caption)#",
					"iconPosition": "only-text",
					"visible": true
				},
				"parentName": "Tabs",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridContainer_x7s98oh",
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
				},
				"parentName": "NomenclatureTab",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "NomenclatureExpansionPanel",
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
					"title": "#ResourceString(NomenclatureExpansionPanel_title)#",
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
				"parentName": "GridContainer_x7s98oh",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridContainer_w3fqc80",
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
				"parentName": "NomenclatureExpansionPanel",
				"propertyName": "tools",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "FlexContainer_96zrq7t",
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
				"parentName": "GridContainer_w3fqc80",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailAddBtn_89x7kvc",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailAddBtn_caption)#",
					"icon": "add-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.CreateRecordRequest",
						"params": {
							"entityName": "Product",
							"defaultValues": [
								{
									"attributeName": "BtcLeadProduct",
									"value": "$Id"
								},
								{
									"attributeName": "Category",
									"value": "ad0fecfd-3b90-45c4-a9ac-4af5e6bbd3f2"
								}
							]
						}
					}
				},
				"parentName": "FlexContainer_96zrq7t",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailRefreshBtn_ciri6hi",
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
							"dataSourceName": "GridDetail_s2dctbuDS"
						}
					}
				},
				"parentName": "FlexContainer_96zrq7t",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSettingsBtn_ddftr4l",
				"values": {
					"type": "crt.Button",
					"caption": "#ResourceString(GridDetailSettingsBtn_caption)#",
					"icon": "actions-button-icon",
					"iconPosition": "only-icon",
					"color": "default",
					"size": "medium",
					"clickMode": "menu",
					"menuItems": []
				},
				"parentName": "FlexContainer_96zrq7t",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "GridDetailExportDataBtn_qn66999",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailExportDataBtn_caption)#",
					"icon": "export-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "NomenclatureList",
							"filters": "$GridDetail_s2dctbu | crt.ToCollectionFilters : 'GridDetail_s2dctbu' : $GridDetail_s2dctbu_SelectionState"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_ddftr4l",
				"propertyName": "menuItems",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetailImportDataBtn_as7c1ce",
				"values": {
					"type": "crt.MenuItem",
					"caption": "#ResourceString(GridDetailImportDataBtn_caption)#",
					"icon": "import-button-icon",
					"color": "default",
					"size": "medium",
					"clicked": {
						"request": "crt.ImportDataRequest",
						"params": {
							"entitySchemaName": "Product"
						}
					}
				},
				"parentName": "GridDetailSettingsBtn_ddftr4l",
				"propertyName": "menuItems",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetailSearchFilter_bhznb1u",
				"values": {
					"type": "crt.SearchFilter",
					"placeholder": "#ResourceString(GridDetailSearchFilter_placeholder)#",
					"iconOnly": true,
					"_filterOptions": {
						"expose": [
							{
								"attribute": "GridDetailSearchFilter_bhznb1u_GridDetail_s2dctbu",
								"converters": [
									{
										"converter": "crt.SearchFilterAttributeConverter",
										"args": [
											"GridDetail_s2dctbu"
										]
									}
								]
							}
						],
						"from": [
							"GridDetailSearchFilter_bhznb1u_SearchValue",
							"GridDetailSearchFilter_bhznb1u_FilteredColumnsGroups"
						]
					}
				},
				"parentName": "FlexContainer_96zrq7t",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "GridContainer_itdef53",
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
				"parentName": "NomenclatureExpansionPanel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "NomenclatureList",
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
					"items": "$GridDetail_s2dctbu",
					"activeRow": "$GridDetail_s2dctbu_ActiveRow",
					"selectionState": "$GridDetail_s2dctbu_SelectionState",
					"_selectionOptions": {
						"attribute": "GridDetail_s2dctbu_SelectionState"
					},
					"visible": true,
					"fitContent": true,
					"primaryColumnName": "GridDetail_s2dctbuDS_Id",
					"columns": [
						{
							"id": "c456fa8d-d153-a49c-d8ea-a44e367ad28a",
							"code": "GridDetail_s2dctbuDS_Name",
							"caption": "#ResourceString(GridDetail_s2dctbuDS_Name)#",
							"dataValueType": 28,
							"width": 250
						},
						{
							"id": "77e60022-80c7-1f3e-9a37-7e4e32c32061",
							"code": "GridDetail_s2dctbuDS_Code",
							"path": "Code",
							"caption": "#ResourceString(GridDetail_s2dctbuDS_Code)#",
							"dataValueType": 27,
							"width": 213.99998474121094
						},
						{
							"id": "6803ff66-41c7-53f7-6823-e5387846a8ea",
							"code": "GridDetail_s2dctbuDS_Unit",
							"path": "Unit",
							"caption": "#ResourceString(GridDetail_s2dctbuDS_Unit)#",
							"dataValueType": 10,
							"referenceSchemaName": "Unit",
							"width": 168
						},
						{
							"id": "df155658-54b4-d991-cd34-b40b9d11b686",
							"code": "GridDetail_s2dctbuDS_Currency",
							"path": "Currency",
							"caption": "#ResourceString(GridDetail_s2dctbuDS_Currency)#",
							"dataValueType": 10,
							"referenceSchemaName": "Currency",
							"width": 168
						},
						{
							"id": "c3e8de54-a84d-b2cd-3279-d498654ac4b8",
							"code": "GridDetail_s2dctbuDS_Price",
							"path": "Price",
							"caption": "#ResourceString(GridDetail_s2dctbuDS_Price)#",
							"dataValueType": 6
						},
						{
							"id": "ef654aea-45be-5533-4080-76a9e7ca0c22",
							"code": "GridDetail_s2dctbuDS_BtcTypeDeliveryForGift",
							"path": "BtcTypeDeliveryForGift",
							"caption": "#ResourceString(GridDetail_s2dctbuDS_BtcTypeDeliveryForGift)#",
							"dataValueType": 10,
							"referenceSchemaName": "BtcTypeDeliveryForGift"
						}
					],
					"placeholder": false,
					"bulkActions": []
				},
				"parentName": "GridContainer_itdef53",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_s2dctbu_AddTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Додати тег",
					"icon": "tag-icon",
					"clicked": {
						"request": "crt.AddTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_s2dctbuDS",
							"filters": "$GridDetail_s2dctbu | crt.ToCollectionFilters : 'GridDetail_s2dctbu' : $GridDetail_s2dctbu_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_s2dctbu_SelectionState"
						}
					},
					"items": []
				},
				"parentName": "NomenclatureList",
				"propertyName": "bulkActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_s2dctbu_RemoveTagsBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити тег",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.RemoveTagsInRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_s2dctbuDS",
							"filters": "$GridDetail_s2dctbu | crt.ToCollectionFilters : 'GridDetail_s2dctbu' : $GridDetail_s2dctbu_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_s2dctbu_SelectionState"
						}
					}
				},
				"parentName": "GridDetail_s2dctbu_AddTagsBulkAction",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "GridDetail_s2dctbu_ExportToExcelBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Експорт в Excel",
					"icon": "export-button-icon",
					"clicked": {
						"request": "crt.ExportDataGridToExcelRequest",
						"params": {
							"viewName": "GridDetail_s2dctbu",
							"filters": "$GridDetail_s2dctbu | crt.ToCollectionFilters : 'GridDetail_s2dctbu' : $GridDetail_s2dctbu_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_s2dctbu_SelectionState"
						}
					}
				},
				"parentName": "NomenclatureList",
				"propertyName": "bulkActions",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "GridDetail_s2dctbu_DeleteBulkAction",
				"values": {
					"type": "crt.MenuItem",
					"caption": "Видалити",
					"icon": "delete-button-icon",
					"clicked": {
						"request": "crt.DeleteRecordsRequest",
						"params": {
							"dataSourceName": "GridDetail_s2dctbuDS",
							"filters": "$GridDetail_s2dctbu | crt.ToCollectionFilters : 'GridDetail_s2dctbu' : $GridDetail_s2dctbu_SelectionState | crt.SkipIfSelectionEmpty : $GridDetail_s2dctbu_SelectionState"
						}
					}
				},
				"parentName": "NomenclatureList",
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
					"PDS_BtcMainProductType_gpeqe8v": {
						"modelConfig": {
							"path": "PDS.BtcMainProductType"
						}
					},
					"BtcMainProductCode": {
						"modelConfig": {
							"path": "PDS.BtcMainProductCode"
						}
					},
					"BtcMainProduct2": {
						"modelConfig": {
							"path": "PDS.BtcMainProduct2"
						}
					},
					"BtcFormatProduct": {
						"modelConfig": {
							"path": "PDS.BtcFormatProduct"
						}
					},
					"PDS_BtcLimitUcd_wd7z7ew": {
						"modelConfig": {
							"path": "PDS.BtcLimitUcd"
						}
					},
					"PDS_BtcPeriodUcd_et2g6ob": {
						"modelConfig": {
							"path": "PDS.BtcPeriodUcd"
						}
					},
					"PDS_BtcPeriodOperatorDD_dx9x43k": {
						"modelConfig": {
							"path": "PDS.BtcPeriodOperatorDD"
						}
					},
					"PDS_BtcOperatorDemo_q8g86gf": {
						"modelConfig": {
							"path": "PDS.BtcOperatorDemo"
						}
					},
					"PDS_BtcClientDemo_4ohsdra": {
						"modelConfig": {
							"path": "PDS.BtcClientDemo"
						}
					},
					"PDS_BtcLimitClientUcd_6z6ddb7": {
						"modelConfig": {
							"path": "PDS.BtcLimitClientUcd"
						}
					},
					"PDS_BtcPeriodClientUcd_mnq07fx": {
						"modelConfig": {
							"path": "PDS.BtcPeriodClientUcd"
						}
					},
					"PDS_BtcPeriodClientDD_kbierx1": {
						"modelConfig": {
							"path": "PDS.BtcPeriodClientDD"
						}
					},
					"PDS_BtcGuid1C_pz2lrxq": {
						"modelConfig": {
							"path": "PDS.BtcGuid1C"
						}
					},
					"GridDetail_s2dctbu": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_s2dctbuDS",
							"sortingConfig": {
								"default": [
									{
										"direction": "asc",
										"columnName": "Name"
									}
								]
							},
							"filterAttributes": [
								{
									"name": "GridDetailSearchFilter_bhznb1u_GridDetail_s2dctbu",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_s2dctbuDS_Name": {
									"modelConfig": {
										"path": "GridDetail_s2dctbuDS.Name"
									}
								},
								"GridDetail_s2dctbuDS_Code": {
									"modelConfig": {
										"path": "GridDetail_s2dctbuDS.Code"
									}
								},
								"GridDetail_s2dctbuDS_Unit": {
									"modelConfig": {
										"path": "GridDetail_s2dctbuDS.Unit"
									}
								},
								"GridDetail_s2dctbuDS_Currency": {
									"modelConfig": {
										"path": "GridDetail_s2dctbuDS.Currency"
									}
								},
								"GridDetail_s2dctbuDS_Price": {
									"modelConfig": {
										"path": "GridDetail_s2dctbuDS.Price"
									}
								},
								"GridDetail_s2dctbuDS_BtcTypeDeliveryForGift": {
									"modelConfig": {
										"path": "GridDetail_s2dctbuDS.BtcTypeDeliveryForGift"
									}
								},
								"GridDetail_s2dctbuDS_Id": {
									"modelConfig": {
										"path": "GridDetail_s2dctbuDS.Id"
									}
								}
							}
						}
					},
					"URL": {
						"modelConfig": {
							"path": "PDS.URL"
						}
					},
					"PDS_BtcGoods_wgn8z1p": {
						"modelConfig": {
							"path": "PDS.BtcGoods"
						}
					},
					"Code": {
						"modelConfig": {
							"path": "PDS.Code"
						}
					},
					"PDS_EdlProgramStatus_d6cx9pu": {
						"modelConfig": {
							"path": "PDS.EdlProgramStatus"
						}
					},
					"BtcLeadProduct": {
						"modelConfig": {
							"path": "PDS.BtcLeadProduct"
						}
					},
					"PDS_BtcProductType_ll0fwiy": {
						"modelConfig": {
							"path": "PDS.BtcProductType"
						}
					},
					"PDS_Unit_vs2sg2u": {
						"modelConfig": {
							"path": "PDS.Unit"
						}
					},
					"PDS_BtcNomenclatureCode_gxvexf5": {
						"modelConfig": {
							"path": "PDS.BtcNomenclatureCode"
						}
					},
					"PDS_BtcVAT_xjk1hdd": {
						"modelConfig": {
							"path": "PDS.BtcVAT"
						}
					},
					"BtcMainProduct2_Code": {
						"modelConfig": {
							"path": "PDS.BtcMainProduct2_Code"
						}
					},
					"BtcMainProduct2_BtcMainProductType": {
						"modelConfig": {
							"path": "PDS.BtcMainProduct2_BtcMainProductType"
						}
					},
					"BtcLeadProduct_BtcFormatProduct": {
						"modelConfig": {
							"path": "PDS.BtcLeadProduct_BtcFormatProduct"
						}
					},
					"PDS_EdlShortName_n8x536l": {
						"modelConfig": {
							"path": "PDS.EdlShortName"
						}
					},
					"IsCurrentUserAdmin": {
						"modelConfig": {
							"path": "PageParameters.IsCurrentUserAdmin"
						}
					},
					"IsCurrentUserBillingManager": {
						"modelConfig": {
							"path": "PageParameters.IsCurrentUserBillingManager"
						}
					},
					"IsSeminarDateVisible": {
						"value": false
					},
					"IsCanAddNewUnit": {
						"value": false
					},
					"IsCanNotAddNewUnit": {
						"value": false
					},
					"IsMultiAccessDisabled": {
						"value": false
					},
					"GridDetail_ooe7mj5": {
						"isCollection": true,
						"modelConfig": {
							"path": "GridDetail_ooe7mj5DS",
							"sortingConfig": {
								"default": [
									{
										"direction": "asc",
										"columnName": "Name"
									}
								]
							},
							"filterAttributes": [
								{
									"name": "GridDetailSearchFilter_snp0nyp_GridDetail_ooe7mj5",
									"loadOnChange": true
								}
							]
						},
						"viewModelConfig": {
							"attributes": {
								"GridDetail_ooe7mj5DS_Name": {
									"modelConfig": {
										"path": "GridDetail_ooe7mj5DS.Name"
									}
								},
								"GridDetail_ooe7mj5DS_Code": {
									"modelConfig": {
										"path": "GridDetail_ooe7mj5DS.Code"
									}
								},
								"GridDetail_ooe7mj5DS_Unit": {
									"modelConfig": {
										"path": "GridDetail_ooe7mj5DS.Unit"
									}
								},
								"GridDetail_ooe7mj5DS_Currency": {
									"modelConfig": {
										"path": "GridDetail_ooe7mj5DS.Currency"
									}
								},
								"GridDetail_ooe7mj5DS_Price": {
									"modelConfig": {
										"path": "GridDetail_ooe7mj5DS.Price"
									}
								},
								"GridDetail_ooe7mj5DS_Id": {
									"modelConfig": {
										"path": "GridDetail_ooe7mj5DS.Id"
									}
								}
							}
						}
					},
					"PDS_BtcSeminarDate_jw04oum": {
						"modelConfig": {
							"path": "PDS.BtcSeminarDate"
						}
					},
					"DataGrid_0ykadyu": {
						"isCollection": true,
						"modelConfig": {
							"path": "DataGrid_0ykadyuDS",
							"sortingConfig": {
								"default": [
									{
										"direction": "desc",
										"columnName": "Unit"
									}
								]
							}
						},
						"viewModelConfig": {
							"attributes": {
								"DataGrid_0ykadyuDS_Unit": {
									"modelConfig": {
										"path": "DataGrid_0ykadyuDS.Unit"
									}
								},
								"DataGrid_0ykadyuDS_IsBase": {
									"modelConfig": {
										"path": "DataGrid_0ykadyuDS.IsBase"
									}
								},
								"DataGrid_0ykadyuDS_NumberOfBaseUnits": {
									"modelConfig": {
										"path": "DataGrid_0ykadyuDS.NumberOfBaseUnits"
									}
								},
								"DataGrid_0ykadyuDS_Id": {
									"modelConfig": {
										"path": "DataGrid_0ykadyuDS.Id"
									}
								}
							}
						}
					},
					"MultiAccess": {
						"modelConfig": {
							"path": "PDS.MultiAccess"
						}
					}
				}
			},
			{
				"operation": "merge",
				"path": [
					"attributes",
					"GridDetail_snzncmy",
					"modelConfig"
				],
				"values": {
					"sortingConfig": {
						"default": [
							{
								"direction": "asc",
								"columnName": "NumberOfBaseUnits"
							}
						]
					}
				}
			},
			{
				"operation": "remove",
				"path": [
					"attributes",
					"GridDetail_snzncmy",
					"viewModelConfig",
					"attributes"
				],
				"properties": [
					"GridDetail_snzncmyDS_UnitShortName"
				]
			}
		]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
		modelConfigDiff: /**SCHEMA_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"dataSources"
				],
				"values": {
					"GridDetail_s2dctbuDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Product",
							"attributes": {
								"Name": {
									"path": "Name"
								},
								"Code": {
									"path": "Code"
								},
								"Unit": {
									"path": "Unit"
								},
								"Currency": {
									"path": "Currency"
								},
								"Price": {
									"path": "Price"
								},
								"BtcTypeDeliveryForGift": {
									"path": "BtcTypeDeliveryForGift"
								}
							}
						}
					},
					"GridDetail_ooe7mj5DS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "Product",
							"attributes": {
								"Name": {
									"path": "Name"
								},
								"Code": {
									"path": "Code"
								},
								"Unit": {
									"path": "Unit"
								},
								"Currency": {
									"path": "Currency"
								},
								"Price": {
									"path": "Price"
								}
							}
						}
					},
					"DataGrid_0ykadyuDS": {
						"type": "crt.EntityDataSource",
						"scope": "viewElement",
						"config": {
							"entitySchemaName": "ProductUnit",
							"attributes": {
								"Unit": {
									"path": "Unit"
								},
								"IsBase": {
									"path": "IsBase"
								},
								"NumberOfBaseUnits": {
									"path": "NumberOfBaseUnits"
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
					"PDS",
					"config"
				],
				"values": {
					"attributes": {
						"BtcMainProduct2_Code": {
							"path": "BtcMainProduct2.Code",
							"type": "ForwardReference"
						},
						"BtcMainProduct2_BtcMainProductType": {
							"path": "BtcMainProduct2.BtcMainProductType",
							"type": "ForwardReference"
						},
						"BtcLeadProduct_BtcFormatProduct": {
							"path": "BtcLeadProduct.BtcFormatProduct",
							"type": "ForwardReference"
						}
					}
				}
			},
			{
				"operation": "remove",
				"path": [
					"dataSources",
					"GridDetail_snzncmyDS",
					"config",
					"attributes"
				],
				"properties": [
					"UnitShortName"
				]
			},
			{
				"operation": "remove",
				"path": [
					"dependencies"
				],
				"properties": [
					"GridDetail_5l564xcDS",
					"GridDetail_u3fligeDS"
				]
			},
			{
				"operation": "merge",
				"path": [
					"dependencies"
				],
				"values": {
					"GridDetail_s2dctbuDS": [
						{
							"attributePath": "BtcLeadProduct",
							"relationPath": "PDS.Id"
						}
					],
					"GridDetail_ooe7mj5DS": [
						{
							"attributePath": "BtcMainProduct2",
							"relationPath": "PDS.Id"
						}
					],
					"DataGrid_0ykadyuDS": [
						{
							"attributePath": "Product",
							"relationPath": "PDS.Id"
						}
					]
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.Products_FormPage()/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});