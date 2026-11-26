/** Lo que responde la API al crear un ciclo (201). */
export interface NuevoCicloResponse {
  id: number;

  // Cuántos grupos se copiaron del ciclo anterior (0 si no se pidió copiar).
  gruposCopiados: number;
}
