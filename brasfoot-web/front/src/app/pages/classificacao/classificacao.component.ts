import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatchService } from '../../services/match.service';
import { StandingDto, MatchDto } from '../../models/match.model';

@Component({
  selector: 'app-classificacao',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './classificacao.component.html',
  styleUrl: './classificacao.component.scss'
})
export class ClassificacaoComponent implements OnInit {
  private readonly matchService = inject(MatchService);
  private readonly router = inject(Router);

  standings = signal<StandingDto[]>([]);
  matches = signal<MatchDto[]>([]);
  loading = signal(true);
  error = signal('');
  activeTab = signal<'classificacao' | 'historico'>('classificacao');

  ngOnInit(): void {
    this.loadData();
  }

  private loadData(): void {
    let standingsDone = false;
    let matchesDone = false;

    const checkDone = () => {
      if (standingsDone && matchesDone) this.loading.set(false);
    };

    this.matchService.getStandings().subscribe({
      next: (data) => { this.standings.set(data); standingsDone = true; checkDone(); },
      error: () => { this.error.set('Erro ao carregar classificação.'); standingsDone = true; checkDone(); }
    });

    this.matchService.getMatches().subscribe({
      next: (data) => {
        const played = data.filter(m => m.golsTimeCasa !== 0 || m.golsTimeFora !== 0);
        this.matches.set(played.sort((a, b) => b.rodada - a.rodada));
        matchesDone = true;
        checkDone();
      },
      error: () => { matchesDone = true; checkDone(); }
    });
  }

  setTab(tab: 'classificacao' | 'historico'): void {
    this.activeTab.set(tab);
  }

  goBack(): void {
    this.router.navigate(['/']);
  }
}
