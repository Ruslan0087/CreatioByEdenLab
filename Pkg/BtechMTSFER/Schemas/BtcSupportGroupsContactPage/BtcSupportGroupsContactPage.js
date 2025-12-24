define("BtcSupportGroupsContactPage", [], function() {
  return {
    entitySchemaName: "BtcSupportGroupsContact",

    details: /**SCHEMA_DETAILS*/{
      Files: {
        schemaName: "FileDetailV2",
        entitySchemaName: "BtcSupportGroupsContactFile",
        filter: {
          masterColumn: "Id",
          detailColumn: "BtcSupportGroupsContact"
        }
      },
      BtcManagersSupportGroupsDetail: {
        schemaName: "BtcManagersSupportGroupsDetail",
        entitySchemaName: "BtcManagersSupportGroups",
        filter: {
          detailColumn: "BtcBtcSupportGroupsContact",
          masterColumn: "Id"
        }
      }
    }/**SCHEMA_DETAILS*/,

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "BtcName",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab06bfd2adTabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab06bfd2adTabLabelTabCaption"
          },
          items: [],
          order: 0
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcManagersSupportGroupsDetail",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab06bfd2adTabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "NotesAndFilesTab",
        values: {
          caption: {
            bindTo: "Resources.Strings.NotesAndFilesTabCaption"
          },
          items: [],
          order: 1
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 1
      },
      {
        operation: "insert",
        name: "Files",
        values: {
          itemType: 2
        },
        parentName: "NotesAndFilesTab",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "NotesControlGroup",
        values: {
          itemType: 15,
          caption: {
            bindTo: "Resources.Strings.NotesGroupCaption"
          },
          items: []
        },
        parentName: "NotesAndFilesTab",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "Notes",
        values: {
          bindTo: "BtcNotes",
          dataValueType: 1,
          contentType: 4,
          layout: {
            column: 0,
            row: 0,
            colSpan: 24
          },
          labelConfig: {
            visible: false
          },
          controlConfig: {
            imageLoaded: {
              bindTo: "insertImagesToNotes"
            },
            images: {
              bindTo: "NotesImagesCollection"
            }
          }
        },
        parentName: "NotesControlGroup",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "ESNTab",
        values: {
          order: 2
        }
      }
    ]/**SCHEMA_DIFF*/
  };
});
