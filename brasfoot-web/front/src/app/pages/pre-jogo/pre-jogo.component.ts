import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { forkJoin } from 'rxjs';
import { TeamService } from '../../services/team.service';
import { MatchService } from '../../services/match.service';
import { TeamDetailDto, PlayerDto } from '../../models/team.model';
import { MatchDto } from '../../models/match.model';

@Component({
  selector: 'app-pre-jogo',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './pre-jogo.component.html',
  styleUrl: './pre-jogo.component.scss'
})
export class PreJogoComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly teamService = inject(TeamService);
  private readonly matchService = inject(MatchService);

  team = signal<TeamDetailDto | null>(null);
  nextMatch = signal<MatchDto | null>(null);
  nomeTecnico = signal('');
  loading = signal(true);
  error = signal('');

  starters = computed(() =>
    this.team()?.players.filter(p => p.spec?.titularidade === 1) ?? []
  );
  reserves = computed(() =>
    this.team()?.players.filter(p => p.spec?.titularidade === 0) ?? []
  );

  ngOnInit(): void {
    const teamId = Number(this.route.snapshot.paramMap.get('id'));
    const tecnico = this.route.snapshot.queryParamMap.get('tecnico') ?? '';
    this.nomeTecnico.set(tecnico);

    forkJoin({
      team: this.teamService.getTeamDetail(teamId),
      matches: this.matchService.getMatches()
    }).subscribe({
      next: ({ team, matches }) => {
        this.team.set(team);
        const unplayed = matches.filter(
          m =>
            (m.timeCasaId === teamId || m.timeForaId === teamId) &&
            m.golsTimeCasa === 0 &&
            m.golsTimeFora === 0
        );
        this.nextMatch.set(unplayed[0] ?? null);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Erro ao carregar dados do time.');
        this.loading.set(false);
      }
    });
  }

  playMatch(): void {
    const match = this.nextMatch();
    if (!match) return;
    this.router.navigate(['/simulacao', match.id], {
      queryParams: { tecnico: this.nomeTecnico() }
    });
  }

  goBack(): void {
    this.router.navigate(['/']);
  }

  posicaoLabel(posicao: string): string {
    const map: Record<string, string> = {
      GOL: 'GOL',
      ZAG: 'ZAG',
      LAT: 'LAT',
      VOL: 'VOL',
      MEI: 'MEI',
      ATA: 'ATA'
    };
    return map[posicao] ?? posicao;
  }

  trackById(_: number, item: PlayerDto): number {
    return item.id;
  }
}
