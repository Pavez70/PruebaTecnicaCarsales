import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { EpisodesResponse, EpisodeByIdResponse } from '../models/episode.model';

@Injectable({
  providedIn: 'root'
})
export class EpisodeService {
  private http = inject(HttpClient);
  private apiUrl = environment.apiurl;

  getEpisodes(page: number = 1, name?: string, episode?: string): Observable<EpisodesResponse> {
    let params = new HttpParams().set('page', page.toString());

    if (name) params = params.set('name', name);
    if (episode) params = params.set('episode', episode);

    return this.http.get<EpisodesResponse>(`${this.apiUrl}/episodes`, { params });
  }

  getEpisodeById(id: number): Observable<EpisodeByIdResponse> {
    return this.http.get<EpisodeByIdResponse>(`${this.apiUrl}/episodes/${id}`);
  }
}
