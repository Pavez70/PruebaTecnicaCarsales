import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EpisodeService } from '../../services/episode.services';
import { Episode, EpisodesResponse } from '../../models/episode.model';

@Component({
  selector: 'app-episode-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="episode-container">
      <h1>Rick & Morty Episodes</h1>

  
      <div class="filters">
        <input
          type="text"
          placeholder="Filter by name..."
          [(ngModel)]="nameFilter"
          (input)="onFilterChange()"
        >
        <input
          type="text"
          placeholder="Filter by episode code..."
          [(ngModel)]="episodeFilter"
          (input)="onFilterChange()"
        >
        <button (click)="clearFilters()">Clear Filters</button>
      </div>


      <div *ngIf="loading()" class="loading">Loading episodes...</div>

      <!-- Error -->
      <div *ngIf="error()" class="error">{{ error() }}</div>


      <div *ngIf="!loading() && !error()" class="episodes-grid">
        <div *ngFor="let episode of episodes()" class="episode-card">
          <h3>{{ episode.name }}</h3>
          <p><strong>Episode:</strong> {{ episode.episodeCode }}</p>
          <p><strong>Air Date:</strong> {{ episode.airDate }}</p>
          <p><strong>Characters:</strong> {{ episode.characterCount }}</p>
          <button (click)="viewEpisodeDetails(episode.id)">View Details</button>
        </div>
      </div>

      <div *ngIf="!loading() && !error() && episodes().length > 0" class="pagination">
        <button
          (click)="previousPage()"
          [disabled]="!pagination().hasPrevious">
          Previous
        </button>

        <span>Page {{ pagination().currentPage }} of {{ pagination().totalPages }}</span>

        <button
          (click)="nextPage()"
          [disabled]="!pagination().hasNext">
          Next
        </button>
      </div>


      <div *ngIf="appliedFilters().hasFilters" class="applied-filters">
        <h4>Applied Filters:</h4>
        <p *ngIf="appliedFilters().name">Name: {{ appliedFilters().name }}</p>
        <p *ngIf="appliedFilters().episodeCode">Episode: {{ appliedFilters().episodeCode }}</p>
      </div>
    </div>
  `,
  styles: [`
    .episode-container {
      max-width: 1200px;
      margin: 0 auto;
      padding: 20px;
    }

    .filters {
      margin-bottom: 20px;
      display: flex;
      gap: 10px;
      flex-wrap: wrap;
    }

    .filters input {
      padding: 8px 12px;
      border: 1px solid #ddd;
      border-radius: 4px;
      min-width: 200px;
    }

    .filters button {
      padding: 8px 16px;
      background: #007bff;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
    }

    .filters button:hover {
      background: #0056b3;
    }

    .episodes-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
      gap: 20px;
      margin-bottom: 20px;
    }

    .episode-card {
      border: 1px solid #ddd;
      border-radius: 8px;
      padding: 16px;
      background: white;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }

    .episode-card h3 {
      margin-top: 0;
      color: #333;
    }

    .episode-card button {
      margin-top: 10px;
      padding: 6px 12px;
      background: #28a745;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
    }

    .pagination {
      display: flex;
      justify-content: center;
      align-items: center;
      gap: 20px;
      margin: 20px 0;
    }

    .pagination button {
      padding: 8px 16px;
      border: 1px solid #ddd;
      background: white;
      cursor: pointer;
      border-radius: 4px;
    }

    .pagination button:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }

    .pagination button:not(:disabled):hover {
      background: #f8f9fa;
    }

    .loading, .error {
      text-align: center;
      padding: 20px;
      font-size: 18px;
    }

    .error {
      color: #dc3545;
    }

    .applied-filters {
      background: #f8f9fa;
      padding: 15px;
      border-radius: 4px;
      margin-top: 20px;
    }
  `]
})
export class EpisodeListComponent implements OnInit {
  private episodeService = inject(EpisodeService);


  episodes = signal<Episode[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  pagination = signal({
    currentPage: 1,
    totalPages: 1,
    totalCount: 0,
    hasNext: false,
    hasPrevious: false
  });
  appliedFilters = signal({
    name: null as string | null,
    episodeCode: null as string | null,
    hasFilters: false
  });


  nameFilter = '';
  episodeFilter = '';

  ngOnInit() {
    this.loadEpisodes();
  }

  loadEpisodes() {
    this.loading.set(true);
    this.error.set(null);

    this.episodeService.getEpisodes(
      this.pagination().currentPage,
      this.nameFilter || undefined,
      this.episodeFilter || undefined
    ).subscribe({
      next: (response: EpisodesResponse) => {
        this.episodes.set(response.episodes);
        this.pagination.set(response.pagination);
        this.appliedFilters.set(response.appliedFilters);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.error.set('Error loading episodes. Please try again.');
        this.loading.set(false);
        console.error('Error loading episodes:', err);
      }
    });
  }

  onFilterChange() {
    // Reset to page 1 when filters change
    this.pagination.update(p => ({ ...p, currentPage: 1 }));
    this.loadEpisodes();
  }

  clearFilters() {
    this.nameFilter = '';
    this.episodeFilter = '';
    this.onFilterChange();
  }

  nextPage() {
    if (this.pagination().hasNext) {
      this.pagination.update(p => ({ ...p, currentPage: p.currentPage + 1 }));
      this.loadEpisodes();
    }
  }

  previousPage() {
    if (this.pagination().hasPrevious) {
      this.pagination.update(p => ({ ...p, currentPage: p.currentPage - 1 }));
      this.loadEpisodes();
    }
  }

  viewEpisodeDetails(id: number) {

    console.log('View episode details:', id);
    alert(`Viewing episode ${id} - Implement navigation here`);
  }
}
