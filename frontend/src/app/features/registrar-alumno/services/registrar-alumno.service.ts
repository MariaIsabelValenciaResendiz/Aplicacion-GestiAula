import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';
import { AlumnoLista } from '../models/alumno-lista.model';
import { Grupo } from '../models/grupo.model';
import { RegistrarAlumnoRequest } from '../models/registrar-alumno-request.model';
import { RegistrarAlumnoResponse } from '../models/registrar-alumno-response.model';
import { RestablecerContrasenaResponse } from '../models/restablecer-contrasena-response.model';

/**
 * Servicio (parte del Modelo en MVVM): llama a la API de Registrar alumno.
 * La dirección de la API sale de environment.apiUrl, nunca se escribe a mano.
 */
@Injectable({ providedIn: 'root' })
export class RegistrarAlumnoService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  // Grupos del profesor, para llenar el selector.
  obtenerGrupos(): Observable<Grupo[]> {
    return this.http.get<Grupo[]>(`${this.apiUrl}/profesor/grupos`, this.opciones());
  }

  // Alumnos del grupo, con su número de lista.
  obtenerAlumnos(idGrupo: number): Observable<AlumnoLista[]> {
    return this.http.get<AlumnoLista[]>(`${this.apiUrl}/alumnos`, {
      ...this.opciones(),
      params: { grupoId: idGrupo },
    });
  }

  // Registra al alumno y a su tutor. Devuelve el expediente y la contraseña temporal.
  registrar(datos: RegistrarAlumnoRequest): Observable<RegistrarAlumnoResponse> {
    return this.http.post<RegistrarAlumnoResponse>(`${this.apiUrl}/alumnos`, datos, this.opciones());
  }

  // Genera una contraseña nueva para el Tutor del alumno. La API la devuelve una sola vez.
  restablecerContrasena(idAlumno: number): Observable<RestablecerContrasenaResponse> {
    return this.http.post<RestablecerContrasenaResponse>(
      `${this.apiUrl}/alumnos/${idAlumno}/restablecer-contrasena`,
      {},
      this.opciones(),
    );
  }

  // PROVISIONAL: mientras no exista el login, la API identifica al profesor con este
  // encabezado (solo en desarrollo). Cuando llegue el login con token, este es el
  // ÚNICO método que se cambia.
  private opciones() {
    return { headers: { 'X-Profesor-Id': '1' } };
  }
}
