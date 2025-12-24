define("EdlContactAddress_MiniPage", /**SCHEMA_DEPS*/[]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/()/**SCHEMA_ARGS*/ {
	return {
		viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
			{
				"operation": "remove",
				"name": "ContinueInOtherPageButton"
			},
			{
				"operation": "merge",
				"name": "MainContainer",
				"values": {
					"columns": [
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)",
						"minmax(32px, 1fr)"
					],
					"alignItems": "stretch"
				}
			},
			{
				"operation": "insert",
				"name": "AddressType",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 1,
						"colSpan": 3,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.ContactAddressDS_AddressType_02pnszy",
					"labelPosition": "above",
					"control": "$ContactAddressDS_AddressType_02pnszy",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": []
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "addRecord_r1196g2",
				"values": {
					"code": "addRecord",
					"type": "crt.ComboboxSearchTextAction",
					"icon": "combobox-add-new",
					"caption": "#ResourceString(addRecord_r1196g2_caption)#",
					"clicked": {
						"request": "crt.CreateRecordFromLookupRequest",
						"params": {}
					}
				},
				"parentName": "AddressType",
				"propertyName": "listActions",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Primary",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 1,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Checkbox",
					"label": "$Resources.Strings.ContactAddressDS_Primary_d7zytjg",
					"labelPosition": "above",
					"control": "$ContactAddressDS_Primary_d7zytjg"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Country",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 2,
						"colSpan": 4,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.ContactAddressDS_Country_c0yy6is",
					"labelPosition": "above",
					"control": "$ContactAddressDS_Country_c0yy6is",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "Region",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 3,
						"colSpan": 4,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.ContactAddressDS_Region_dxvyvpt",
					"labelPosition": "above",
					"control": "$ContactAddressDS_Region_dxvyvpt",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": "",
					"mode": "List"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "City",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 4,
						"colSpan": 4,
						"rowSpan": 1
					},
					"type": "crt.ComboBox",
					"label": "$Resources.Strings.ContactAddressDS_City_qh38f0f",
					"labelPosition": "above",
					"control": "$ContactAddressDS_City_qh38f0f",
					"listActions": [],
					"showValueAsLink": true,
					"controlActions": [],
					"mode": "List",
					"visible": true,
					"readonly": false,
					"placeholder": "",
					"tooltip": ""
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcStreet",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 5,
						"colSpan": 3,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.ContactAddressDS_BtcStreet_812rz9f",
					"labelPosition": "above",
					"control": "$ContactAddressDS_BtcStreet_812rz9f"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcHouse",
				"values": {
					"layoutConfig": {
						"column": 4,
						"row": 5,
						"colSpan": 1,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.ContactAddressDS_BtcHouse_mcucf24",
					"labelPosition": "above",
					"control": "$ContactAddressDS_BtcHouse_mcucf24"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "BtcStreetType",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 6,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.ContactAddressDS_BtcStreetType_mi4dvir",
					"labelPosition": "above",
					"control": "$ContactAddressDS_BtcStreetType_mi4dvir"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "Zip",
				"values": {
					"layoutConfig": {
						"column": 3,
						"row": 6,
						"colSpan": 2,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": false,
					"label": "$Resources.Strings.ContactAddressDS_Zip_6istrhh",
					"labelPosition": "above",
					"control": "$ContactAddressDS_Zip_6istrhh"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "Address",
				"values": {
					"layoutConfig": {
						"column": 1,
						"row": 7,
						"colSpan": 4,
						"rowSpan": 1
					},
					"type": "crt.Input",
					"multiline": true,
					"label": "$Resources.Strings.ContactAddressDS_Address_5uwsjdf",
					"labelPosition": "above",
					"control": "$ContactAddressDS_Address_5uwsjdf"
				},
				"parentName": "MainContainer",
				"propertyName": "items",
				"index": 9
			}
		]/**SCHEMA_VIEW_CONFIG_DIFF*/,
		viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
			{
				"operation": "merge",
				"path": [
					"attributes"
				],
				"values": {
					"ContactAddressDS_Address_5uwsjdf": {
						"modelConfig": {
							"path": "ContactAddressDS.Address"
						}
					},
					"ContactAddressDS_Country_c0yy6is": {
						"modelConfig": {
							"path": "ContactAddressDS.Country"
						}
					},
					"ContactAddressDS_Region_dxvyvpt": {
						"modelConfig": {
							"path": "ContactAddressDS.Region"
						}
					},
					"ContactAddressDS_City_qh38f0f": {
						"modelConfig": {
							"path": "ContactAddressDS.City"
						}
					},
					"ContactAddressDS_AddressType_02pnszy": {
						"modelConfig": {
							"path": "ContactAddressDS.AddressType"
						}
					},
					"ContactAddressDS_Primary_d7zytjg": {
						"modelConfig": {
							"path": "ContactAddressDS.Primary"
						}
					},
					"ContactAddressDS_BtcStreet_812rz9f": {
						"modelConfig": {
							"path": "ContactAddressDS.BtcStreet"
						}
					},
					"ContactAddressDS_BtcStreetType_mi4dvir": {
						"modelConfig": {
							"path": "ContactAddressDS.BtcStreetType"
						}
					},
					"ContactAddressDS_Zip_6istrhh": {
						"modelConfig": {
							"path": "ContactAddressDS.Zip"
						}
					},
					"ContactAddressDS_BtcHouse_mcucf24": {
						"modelConfig": {
							"path": "ContactAddressDS.BtcHouse"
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
						"ContactAddressDS": {
							"type": "crt.EntityDataSource",
							"scope": "page",
							"config": {
								"entitySchemaName": "ContactAddress"
							}
						}
					},
					"primaryDataSourceName": "ContactAddressDS"
				}
			}
		]/**SCHEMA_MODEL_CONFIG_DIFF*/,
		handlers: /**SCHEMA_HANDLERS*/[]/**SCHEMA_HANDLERS*/,
		converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
		validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
	};
});