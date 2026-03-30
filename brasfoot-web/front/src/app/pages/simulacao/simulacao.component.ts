import { Component, OnInit, OnDestroy, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import * as signalR from '@microsoft/signalr';

interface EventoPartida {
  minuto: number;
  tipo: string;
  time: string;
  jogador: string;
  placarCasa: number;
  placarFora: number;
}

interface PartidaFinalizada {
  matchId: number;
  golsTimeCasa: number;
  golsTimeFora: number;
  nomeTimeCasa: string;
  nomeTimeFora: string;
}

@Component({
  selector: 'app-simulacao',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './simulacao.component.html',
  styleUrl: './simulacao.component.scss'
})
export class SimulacaoComponent implements OnInit, OnDestroy {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  private connection: signalR.HubConnection | null = null;

  matchId = signal(0);
  timeCasaNome = signal('');
  timeForaNome = signal('');
  placarCasa = signal(0);
  placarFora = signal(0);
  minutoAtual = signal(0);
  eventos = signal<EventoPartida[]>([]);
  simulando = signal(false);
  finalizado = signal(false);
  erro = signal('');
  resultado = signal<PartidaFinalizada | null>(null);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.matchId.set(id);

    const state = history.state as { timeCasaNome?: string; timeForaNome?: string };
    if (state?.timeCasaNome) this.timeCasaNome.set(state.timeCasaNome);
    if (state?.timeForaNome) this.timeForaNome.set(state.timeForaNome);

    this.conectarESimular(id);
  }

  ngOnDestroy(): void {
    this.connection?.stop();
  }

  private conectarESimular(matchId: number): void {
    this.simulando.set(true);

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/match')
      .withAutomaticReconnect()
      .build();

    this.connection.on('EventoPartida', (evento: EventoPartida) => {
      this.minutoAtual.set(evento.minuto);
      this.placarCasa.set(evento.placarCasa);
      this.placarFora.set(evento.placarFora);
      if (evento.tipo === 'Gol') {
        this.eventos.update(evs => [evento, ...evs]);
      }
    });

    this.connection.on('PartidaFinalizada', (res: PartidaFinalizada) => {
      this.resultado.set(res);
      if (!this.timeCasaNome()) this.timeCasaNome.set(res.nomeTimeCasa);
      if (!this.timeForaNome()) this.timeForaNome.set(res.nomeTimeFora);
      this.placarCasa.set(res.golsTimeCasa);
      this.placarFora.set(res.golsTimeFora);
      this.simulando.set(false);
      this.finalizado.set(true);
    });

    this.connection.on('ErroSimulacao', (msg: string) => {
      this.erro.set(msg);
      this.simulando.set(false);
    });

    this.connection
      .start()
      .then(() => this.connection!.invoke('SimularPartida', matchId))
      .catch(() => {
        this.erro.set('Não foi possível conectar ao servidor.');
        this.simulando.set(false);
      });
  }

  goBack(): void {
    this.router.navigate(['/']);
  }

  goToClassificacao(): void {
    this.router.navigate(['/classificacao']);
  }
}
