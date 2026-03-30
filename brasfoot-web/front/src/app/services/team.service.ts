import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TeamDto, TeamDetailDto } from '../models/team.model';

@Injectable({ providedIn: 'root' })
export class TeamService {
  private readonly http = inject(HttpClient);

  getTeams(): Observable<TeamDto[]> {
    return this.http.get<TeamDto[]>('/api/teams');
  }

  getTeamDetail(id: number): Observable<TeamDetailDto> {
    return this.http.get<TeamDetailDto>(`/api/teams/${id}`);
  }
}
