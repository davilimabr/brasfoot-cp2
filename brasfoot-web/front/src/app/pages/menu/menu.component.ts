import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TeamService } from '../../services/team.service';
import { TeamDto } from '../../models/team.model';

@Component({
  selector: 'app-menu',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './menu.component.html',
  styleUrl: './menu.component.scss'
})
export class MenuComponent implements OnInit {
  private readonly teamService = inject(TeamService);
  private readonly router = inject(Router);

  teams = signal<TeamDto[]>([]);
  selectedTeamId = signal<number | null>(null);
  nomeTecnico = signal('');
  loading = signal(true);
  error = signal('');

  ngOnInit(): void {
    this.teamService.getTeams().subscribe({
      next: (teams) => {
        this.teams.set(teams);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Erro ao carregar times. Verifique se a API está rodando.');
        this.loading.set(false);
      }
    });
  }

  get canStart(): boolean {
    return this.selectedTeamId() !== null && this.nomeTecnico().trim().length > 0;
  }

  onTeamChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.selectedTeamId.set(value ? Number(value) : null);
  }

  onNomeTecnicoChange(event: Event): void {
    this.nomeTecnico.set((event.target as HTMLInputElement).value);
  }

  startGame(): void {
    if (!this.canStart) return;
    this.router.navigate(['/pre-jogo', this.selectedTeamId()], {
      queryParams: { tecnico: this.nomeTecnico().trim() }
    });
  }

  goToClassificacao(): void {
    this.router.navigate(['/classificacao']);
  }
}
