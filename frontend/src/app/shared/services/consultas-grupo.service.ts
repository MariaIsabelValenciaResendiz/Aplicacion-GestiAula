import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { AlumnoLista } from '../models/alumno-lista.model';
import { GrupoOpcion } from '../models/grupo-opcion.model';

/**
 * Servicio compartido (Model): las dos consultas que casi todas las pantallas del Profesor
 * necesitan: sus grupos y los alumnos de un grupo. Así no se repiten en cada feature.
 */
@Injectable({ providedIn: 'root' })
export class ConsultasGrupoService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  /** Grupos del profesor (selector de grupo). */
  grupos(): Observable<GrupoOpcion[]> {
    return this.http.get<GrupoOpcion[]>(`${this.base}/profesor/grupos`, this.opciones());
  }

  /** Alumnos de un grupo, con su número de lista. */
  alumnos(idGrupo: number): Observable<AlumnoLista[]> {
    return this.http.get<AlumnoLista[]>(`${this.base}/alumnos`, {
      ...this.opciones(),
      params: { grupoId: idGrupo }
    });
  }

  /**
   * PROVISIONAL: mientras no exista el login real, la API identifica al profesor
   * con este encabezado (solo funciona en Development). Se reemplazará por el token.
   */
  private opciones(): { headers: HttpHeaders } {
    return { headers: new HttpHeaders({ 'X-Profesor-Id': '1' }) };
  }
}
