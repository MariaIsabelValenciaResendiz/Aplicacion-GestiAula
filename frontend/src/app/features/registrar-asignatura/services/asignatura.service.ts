import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';
import { Asignatura } from '../models/asignatura.model';
import { GrupoOpcion } from '../models/grupo-opcion.model';
import { NuevaAsignatura } from '../models/nueva-asignatura.model';

/**
 * Servicio (Model): habla con la API de asignaturas. No tiene lógica de pantalla.
 * La URL base sale de environment.apiUrl (nunca se escribe a mano en el código).
 */
@Injectable({ providedIn: 'root' })
export class AsignaturaService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  /** Grupos del profesor: llena el selector de grupo. */
  grupos(): Observable<GrupoOpcion[]> {
    return this.http.get<GrupoOpcion[]>(`${this.base}/profesor/grupos`, this.opciones());
  }

  /** Asignaturas ya registradas en un grupo. */
  listar(idGrupo: number): Observable<Asignatura[]> {
    return this.http.get<Asignatura[]>(`${this.base}/asignaturas`, {
      ...this.opciones(),
      params: { grupoId: idGrupo }
    });
  }

  /** Registra una asignatura nueva y devuelve la que quedó guardada. */
  registrar(datos: NuevaAsignatura): Observable<Asignatura> {
    return this.http.post<Asignatura>(`${this.base}/asignaturas`, datos, this.opciones());
  }

  /**
   * PROVISIONAL: mientras no exista el login real, la API identifica al profesor
   * con este encabezado (solo funciona en Development). Se reemplazará por el token.
   */
  private opciones(): { headers: HttpHeaders } {
    return { headers: new HttpHeaders({ 'X-Profesor-Id': '1' }) };
  }
}
