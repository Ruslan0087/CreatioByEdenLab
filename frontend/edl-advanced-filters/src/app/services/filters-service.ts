import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable()
export default class FiltersService {
  public filterValue$: Subject<string> = new Subject();
}
