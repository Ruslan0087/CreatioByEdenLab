import { configureLocalization } from '@edenlabllc/sdk/lcz';
import {} from '@edenlabllc/sdk/extensions/handler-chain-service-extensions';
import {} from '@edenlabllc/sdk/extensions/model-extensions';
import {} from '@edenlabllc/sdk/extensions/array-extensions';
import {} from '@edenlabllc/sdk/ui/7x-extensions';
import { registerHooks } from '@edenlabllc/sdk/register-hooks';
import { initializeGraphql } from '@edenlabllc/sdk/graphql';
import _ from 'lodash';

export const configure = (): void => {
  _.noConflict();
  configureLocalization();
  initializeGraphql();
  registerHooks('Expertus.Creatio.FreedomUI');
};
