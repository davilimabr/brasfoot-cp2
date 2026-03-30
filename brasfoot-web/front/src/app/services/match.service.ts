import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MatchDto, StandingDto } from '../models/match.model';

@Injectable({ providedIn: 'root' })
export class MatchService {
  private readonly http = inject(HttpClient);

  getMatches(): Observable<MatchDto[]> {
    return this.http.get<MatchDto[]>('/api/matches');
  }

  getMatch(id: number): Observable<MatchDto> {
    return this.http.get<MatchDto>(`/api/matches/${id}`);
  }

  getStandings(): Observable<StandingDto[]> {
    return this.http.get<StandingDto[]>('/api/standings');
  }
}
