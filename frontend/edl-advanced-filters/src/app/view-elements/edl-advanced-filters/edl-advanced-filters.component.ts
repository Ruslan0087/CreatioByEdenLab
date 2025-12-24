import {
  AfterViewInit,
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges,
  ViewEncapsulation,
} from '@angular/core';
import {
  CrtInput,
  CrtOutput,
  CrtViewElement,
  HandlerChainService,
  generateGuid
} from '@creatio-devkit/common';
import FiltersService from '../../services/filters-service';
import { LoadAdvancedFilterRequest, LoadAdvancedFilterValuesRequest } from '../../../../../requests';

@CrtViewElement({
  type: 'edl.AdvancedFilters',
  selector: 'edl-advanced-filters',
})
@Component({
  selector: 'edl-advanced-filters',
  templateUrl: './edl-advanced-filters.component.html',
  styleUrls: ['./edl-advanced-filters.component.scss'],
  encapsulation: ViewEncapsulation.None,
})
export class EdlAdvancedFilters implements OnChanges, AfterViewInit {
  private _moduleId: string = generateGuid();

  constructor(private filtersService: FiltersService) {}

  @CrtInput()
  @Input()
  public rootSchemaName?: string;

  @CrtInput()
  @Input()
  public value?: string;

  @CrtOutput()
  @Output()
  public valueChange: EventEmitter<string> = new EventEmitter<string>();

  async ngAfterViewInit(): Promise<void> {
    await HandlerChainService.instance.process({
      type: 'edl.LoadAdvancedFilterRequest',
      $context: {},
      renderTo: 'edl-advanced-filters',
      moduleId: this._moduleId
    } as LoadAdvancedFilterRequest);

    this.filtersService.filterValue$.subscribe((value) => {
      this.valueChange.emit(value);
    });
  }
  
  async ngOnChanges(changes: SimpleChanges): Promise<void> {
    await HandlerChainService.instance.process({
      type: 'edl.LoadAdvancedFilterValuesRequest',
      $context: {},
      rootSchemaName: this.rootSchemaName,
      value: this.value,
      moduleId: this._moduleId
    } as LoadAdvancedFilterValuesRequest);
  }
}
