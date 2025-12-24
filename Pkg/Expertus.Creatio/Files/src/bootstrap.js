const packageName = "Expertus.Creatio";
getJsFileUrl = (schema) => Terrasoft.getFileContentUrl(packageName, `src/js/${schema}.js`);
getCssFileUrl = (schema) => Terrasoft.getFileContentUrl(packageName, `src/css/${schema}.css`);

const paths = {
  "@expertus": Terrasoft.getFileContentUrl(packageName, "src/js/expertus.js"),
  "@lcz/en-US": Terrasoft.getFileContentUrl(packageName, "src/lcz/en-US.json"),
  "@lcz/uk-UA": Terrasoft.getFileContentUrl(packageName, "src/lcz/uk-UA.json"),
  "edl-configuration-view-module": getJsFileUrl('edl-configuration-view-module'),
  "edl-client-unit-schema": getJsFileUrl('edl-client-unit-schema')
};

require.config({ paths: paths });

define(
  [
    "@expertus",
    "edl-configuration-view-module",
    "edl-client-unit-schema"
  ],
  function(expertus) {
    expertus.configure();
  }
);
