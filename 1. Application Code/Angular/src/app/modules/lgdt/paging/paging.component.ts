import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';

@Component({
  selector: 'app-paging',
  templateUrl: './paging.component.html',
  styleUrls: ['./paging.component.scss']
})
export class PagingComponent implements OnInit {
  @Input() pageSize: number = 10;
  @Input() pageIndex: number = 1;
  @Input() totalItems: number = 0;
  
  @Output() pageChange = new EventEmitter<{ pageIndex: number, pageSize: number }>();

  totalPages: number = 0;
  pageNumbers: (number | string)[] = []; // Allow strings for ellipsis ("...")

  ngOnInit() {
    this.calculatePages();
  }

  ngOnChanges() {
    this.calculatePages();
  }

  calculatePages() {
    this.totalPages = Math.ceil(this.totalItems / this.pageSize);

    // If total pages are 5 or fewer, show all pages
    if (this.totalPages <= 5) {
      this.pageNumbers = Array(this.totalPages).fill(0).map((_, i) => i + 1);
      return;
    }

    // Define the range of pages to show (max 5 pages)
    const maxPagesToShow = 5;
    const half = Math.floor(maxPagesToShow / 2); // 2 pages on either side of the current page
    let startPage = Math.max(1, this.pageIndex - half);
    let endPage = Math.min(this.totalPages, startPage + maxPagesToShow - 1);

    // Adjust startPage if we're near the end
    if (endPage - startPage + 1 < maxPagesToShow) {
      startPage = Math.max(1, endPage - maxPagesToShow + 1);
    }

    // Generate the page numbers array
    this.pageNumbers = [];
    
    // Always show the first page
    if (startPage > 1) {
      this.pageNumbers.push(1);
      if (startPage > 2) {
        this.pageNumbers.push("..."); // Add ellipsis if there's a gap
      }
    }

    // Add the range of pages
    for (let i = startPage; i <= endPage; i++) {
      this.pageNumbers.push(i);
    }

    // Always show the last page
    if (endPage < this.totalPages) {
      if (endPage < this.totalPages - 1) {
        this.pageNumbers.push("..."); // Add ellipsis if there's a gap
      }
      this.pageNumbers.push(this.totalPages);
    }
  }

  goToPage(page: number | string) {
    if (typeof page === "string") return; // Ignore clicks on ellipsis
    if (page >= 1 && page <= this.totalPages && page !== this.pageIndex) {
      this.pageIndex = page;
      this.calculatePages(); // Recalculate pages to update the range
      this.emitPageChange();
    }
  }

  previousPage() {
    if (this.pageIndex > 1) {
      this.pageIndex--;
      this.calculatePages(); // Recalculate pages to update the range
      this.emitPageChange();
    }
  }

  nextPage() {
    if (this.pageIndex < this.totalPages) {
      this.pageIndex++;
      this.calculatePages(); // Recalculate pages to update the range
      this.emitPageChange();
    }
  }

  onPageSizeChange(newSize: number) {
    this.pageSize = newSize;
    this.pageIndex = 1; // Reset to first page when size changes
    this.calculatePages();
    this.emitPageChange();
  }

  private emitPageChange() {
    this.pageChange.emit({
      pageIndex: this.pageIndex,
      pageSize: this.pageSize
    });
  }
}
