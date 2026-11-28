/** Estados posibles de un ciclo escolar, tal como los manda la API. */
export type EstadoCiclo = 'PorIniciar' | 'EnCurso' | 'Finalizado';

/** Opciones del filtro de estado, con el texto que ve el usuario. */
export const ESTADOS_CICLO: { valor: EstadoCiclo; texto: string }[] = [
  { valor: 'PorIniciar', texto: 'Por iniciar' },
  { valor: 'EnCurso', texto: 'En curso' },
  { valor: 'Finalizado', texto: 'Finalizado' },
];
