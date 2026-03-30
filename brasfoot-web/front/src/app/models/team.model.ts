export interface TeamDto {
  id: number;
  nome: string;
  nomeTecnico: string;
}

export interface TeamStatsDto {
  pontos: number;
  partidasJogadas: number;
  vitorias: number;
  empates: number;
  derrotas: number;
  golsPro: number;
  golsContra: number;
}

export interface PlayerSpecDto {
  ataque: number;
  defesa: number;
  resistencia: number;
  titularidade: number;
  gols: number;
  posicao: string;
}

export interface PlayerDto {
  id: number;
  nome: string;
  teamId: number;
  spec: PlayerSpecDto | null;
}

export interface TeamDetailDto extends TeamDto {
  stats: TeamStatsDto | null;
  players: PlayerDto[];
}
