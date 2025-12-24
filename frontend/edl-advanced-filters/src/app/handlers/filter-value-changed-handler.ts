import {
  BaseRequest,
  BaseRequestHandler,
  CrtRequestHandler
} from '@creatio-devkit/common';
import FiltersService from '../services/filters-service';

@CrtRequestHandler({
  requestType: 'edl.FilterValueChangedRequest',
  type: 'edl.FilterValueChangedHandler'
})
export default class FilterValueChangedHandler extends BaseRequestHandler {
  constructor(private filtersService: FiltersService) {
    super();
  }
  
  async handle(request: BaseRequest<unknown> & { value: string }): Promise<unknown> {
    this.filtersService?.filterValue$.next(request.value);

    return await this.next?.handle(request);
  }
}
