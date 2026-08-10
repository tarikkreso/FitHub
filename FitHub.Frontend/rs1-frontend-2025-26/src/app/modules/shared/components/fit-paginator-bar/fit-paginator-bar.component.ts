import {Component, Input} from '@angular/core';
import {BaseListPagedComponent} from '../../../../core/components/base-classes/base-list-paged-component';

@Component({
  selector: 'app-fit-paginator-bar',
  standalone: false,
  templateUrl: './fit-paginator-bar.component.html',
  styleUrl: './fit-paginator-bar.component.scss',
})
export class FitPaginatorBarComponent {
  // ViewModel is any component that extends BaseListPagedComponent
  @Input({ required: true }) vm!: BaseListPagedComponent<any, any>;

  private static readonly DefaultPageSizes = [5, 10, 25, 50];

  /**
   * Page sizes to offer. Mirrors what mat-paginator does: if the request's
   * current page size isn't one of the presets, it is merged in rather than
   * dropped, so the trigger never renders blank on an unexpected value.
   */
  get pageSizeOptions(): number[] {
    const current = this.vm.request.paging.pageSize;
    const options = FitPaginatorBarComponent.DefaultPageSizes;
    return options.includes(current) ? options : [...options, current].sort((a, b) => a - b);
  }
}
