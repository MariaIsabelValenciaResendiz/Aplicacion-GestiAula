import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../../environments/environment';
import { DatosDocente } from '../models/datos-docente.model';
import { Docente } from '../models/docente.model';
import { DocenteLista } from '../models/docente-lista.model';
import { RegistrarDocenteRequest } from '../models/registrar-docente-request.model';
import { RegistrarDocenteResponse } from '../models/registrar-docente-response.model';

/**
 * Servicio (Model): habla con la API de docentes del Director. No tiene lógica de pantalla.
 * La URL base sale de environment.apiUrl y el token de la sesión lo agrega el interceptor.
 */
@Injectable({ providedIn: 'root' })
export class DocentesService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/director/docentes`;

  /** Lista de docentes. Con soloActivos = true no incluye a los dados de baja. */
  listar(soloActivos = false): Observable<DocenteLista[]> {
    return this.http.get<DocenteLista[]>(this.base, soloActivos ? { params: { soloActivos: true } } : {});
  }

  /** Busca un docente por su expediente. Responde 404 si no existe. */
  buscar(expediente: string): Observable<Docente> {
    return this.http.get<Docente>(`${this.base}/${encodeURIComponent(expediente)}`);
  }

  /** Registra un docente nuevo. Devuelve su id y el expediente generado. */
  registrar(datos: RegistrarDocenteRequest): Observable<RegistrarDocenteResponse> {
    return this.http.post<RegistrarDocenteResponse>(this.base, datos);
  }

  /** Modifica los datos personales de un docente (204). */
  modificar(id: number, datos: DatosDocente): Observable<void> {
    return this.http.put<void>(`${this.base}/${id}`, datos);
  }

  /** Da de baja a un docente (204) y libera sus grupos. Responde 409 si ya estaba de baja. */
  darDeBaja(id: number): Observable<void> {
    return this.http.patch<void>(`${this.base}/${id}/baja`, null);
  }
}
