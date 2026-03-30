export interface MatchDto {
  id: number;
  rodada: number;
  timeCasaId: number;
  timeCasaNome: string;
  timeForaId: number;
  timeForaNome: string;
  golsTimeCasa: number;
  golsTimeFora: number;
  dataHora: string;
}

export interface StandingDto {
  posicao: number;
  teamId: number;
  nome: string;
  pontos: number;
  partidasJogadas: number;
  vitorias: number;
  empates: number;
  derrotas: number;
  golsPro: number;
  golsContra: number;
  saldoGols: number;
}
