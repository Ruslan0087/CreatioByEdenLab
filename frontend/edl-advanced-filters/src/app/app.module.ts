import {DoBootstrap, Injector, NgModule, ProviderToken} from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import {bootstrapCrtModule, CrtModule} from '@creatio-devkit/common';
import { EdlAdvancedFilters } from './view-elements/edl-advanced-filters/edl-advanced-filters.component';
import { createCustomElement } from '@angular/elements';
import FilterValueChangedHandler from './handlers/filter-value-changed-handler';
import FiltersService from './services/filters-service';

@CrtModule({
  viewElements: [
    EdlAdvancedFilters
  ],
  requestHandlers: [ FilterValueChangedHandler ]
})
@NgModule({
  declarations: [ EdlAdvancedFilters ],
  imports: [
    BrowserModule
  ],
  providers: [
    FiltersService
  ],
})
export class AppModule implements DoBootstrap {
  constructor(private _injector: Injector) {}

  ngDoBootstrap(): void {
    const element = createCustomElement(EdlAdvancedFilters, {
      injector: this._injector
    });
    customElements.define('edl-advanced-filters', element);

    bootstrapCrtModule('edl_advanced_filters', AppModule, {
      resolveDependency: (token) => this._injector.get(<ProviderToken<unknown>>token)
    });
  }
}