
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-search',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './fuzzy-search.html',
  styleUrl: './fuzzy-search.scss',
})
export class FuzzySearch {

  // Determines where search is coming from (category / products etc.)
  @Input() origin: string = '';

  // Sends search value back to parent
  @Output() searchTriggered = new EventEmitter<string>();

  searchText: string = '';

  onSearch(): void {
    this.searchTriggered.emit(this.searchText.trim());
  }
}
