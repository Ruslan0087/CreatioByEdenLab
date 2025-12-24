define("EdlCampaignParameterInMailing_MiniPage", /**SCHEMA_DEPS*/["@expertus"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(expertus)/**SCHEMA_ARGS*/ {
  return {
    viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
      {
        "operation": "insert",
        "name": "EmailCampaign",
        "values": {
          "layoutConfig": {
            "column": 1,
            "row": 1,
            "colSpan": 1,
            "rowSpan": 1
          },
          "type": "crt.ComboBox",
          "label": "$Resources.Strings.EmailCampaign",
          "labelPosition": "above",
          "control": "$EmailCampaign",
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
        "name": "addRecord_qqw6mgv",
        "values": {
          "code": "addRecord",
          "type": "crt.ComboboxSearchTextAction",
          "icon": "combobox-add-new",
          "caption": "#ResourceString(addRecord_qqw6mgv_caption)#",
          "clicked": {
            "request": "crt.CreateRecordFromLookupRequest",
            "params": {}
          }
        },
        "parentName": "EmailCampaign",
        "propertyName": "listActions",
        "index": 0
      },
      {
        "operation": "insert",
        "name": "Lot",
        "values": {
          "layoutConfig": {
            "column": 1,
            "row": 2,
            "colSpan": 1,
            "rowSpan": 1
          },
          "type": "crt.ComboBox",
          "label": "$Resources.Strings.Lot",
          "labelPosition": "above",
          "control": "$Lot",
          "listActions": [],
          "showValueAsLink": true,
          "controlActions": [],
          "mode": "SelectionWindow"
        },
        "parentName": "MainContainer",
        "propertyName": "items",
        "index": 1
      },
      {
        "operation": "insert",
        "name": "Campaign",
        "values": {
          "layoutConfig": {
            "column": 1,
            "row": 3,
            "colSpan": 1,
            "rowSpan": 1
          },
          "type": "crt.Input",
          "multiline": false,
          "label": "$Resources.Strings.Campaign",
          "labelPosition": "above",
          "control": "$Campaign"
        },
        "parentName": "MainContainer",
        "propertyName": "items",
        "index": 2
      },
      {
        "operation": "insert",
        "name": "Printable",
        "values": {
          "layoutConfig": {
            "column": 1,
            "row": 4,
            "colSpan": 1,
            "rowSpan": 1
          },
          "type": "crt.ComboBox",
          "label": "$Resources.Strings.SysModuleReport",
          "labelPosition": "above",
          "control": "$SysModuleReport",
          "listActions": [],
          "showValueAsLink": true,
          "controlActions": []
        },
        "parentName": "MainContainer",
        "propertyName": "items",
        "index": 3
      },
      {
        "operation": "insert",
        "name": "StartDate",
        "values": {
          "layoutConfig": {
            "column": 1,
            "row": 5,
            "colSpan": 1,
            "rowSpan": 1
          },
          "type": "crt.DateTimePicker",
          "pickerType": "date",
          "label": "$Resources.Strings.StartDate",
          "labelPosition": "above",
          "control": "$StartDate"
        },
        "parentName": "MainContainer",
        "propertyName": "items",
        "index": 4
      },
      {
        "operation": "insert",
        "name": "MailingId",
        "values": {
          "layoutConfig": {
            "column": 1,
            "row": 6,
            "colSpan": 1,
            "rowSpan": 1
          },
          "type": "crt.Input",
          "multiline": false,
          "label": "$Resources.Strings.MailingId",
          "labelPosition": "above",
          "control": "$MailingId",
          "visible": true,
          "readonly": true,
          "placeholder": "",
          "tooltip": ""
        },
        "parentName": "MainContainer",
        "propertyName": "items",
        "index": 5
      }
    ]/**SCHEMA_VIEW_CONFIG_DIFF*/,
    viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
      {
        "operation": "merge",
        "path": [
          "attributes"
        ],
        "values": {
          "Id": {
            "modelConfig": {
              "path": "EdlCampaignParameterInMailingDS.Id"
            }
          },
          "Lot": {
            "modelConfig": {
              "path": "EdlCampaignParameterInMailingDS.Lot"
            }
          },
          "Campaign": {
            "modelConfig": {
              "path": "EdlCampaignParameterInMailingDS.Campaign"
            }
          },
          "SysModuleReport": {
            "modelConfig": {
              "path": "EdlCampaignParameterInMailingDS.SysModuleReport",
              "filterAttributes": [
                {
                  "loadOnChange": true,
                  "name": "SysModuleReportFilter"
                }
              ]
            }
          },
          "StartDate": {
            "modelConfig": {
              "path": "EdlCampaignParameterInMailingDS.StartDate"
            }
          },
          "MailingId": {
            "modelConfig": {
              "path": "EdlCampaignParameterInMailingDS.MailingId"
            }
          },
          "EmailCampaign": {
            "modelConfig": {
              "path": "EdlCampaignParameterInMailingDS.EmailCampaign"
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
            "EdlCampaignParameterInMailingDS": {
              "type": "crt.EntityDataSource",
              "scope": "page",
              "config": {
                "entitySchemaName": "EdlCampaignParameterInMailing"
              }
            }
          },
          "primaryDataSourceName": "EdlCampaignParameterInMailingDS"
        }
      }
    ]/**SCHEMA_MODEL_CONFIG_DIFF*/,
    handlers: /**SCHEMA_HANDLERS*/expertus.ui.pages.EdlCampaignParameterInMailing_MiniPage()/**SCHEMA_HANDLERS*/,
    converters: /**SCHEMA_CONVERTERS*/{}/**SCHEMA_CONVERTERS*/,
    validators: /**SCHEMA_VALIDATORS*/{}/**SCHEMA_VALIDATORS*/
  };
});