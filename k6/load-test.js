import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5088';

export const options = {
  stages: [
    { duration: '15s', target: 5 },
    { duration: '30s', target: 15 },
    { duration: '15s', target: 0 },
  ],
  thresholds: {
    http_req_failed: ['rate<0.05'],
    http_req_duration: ['p(95)<800'],
  },
};

const headers = {
  'Content-Type': 'application/json',
};

function postJson(path, body) {
  return http.post(`${BASE_URL}${path}`, JSON.stringify(body), { headers });
}

function putJson(path, body) {
  return http.put(`${BASE_URL}${path}`, JSON.stringify(body), { headers });
}

export function setup() {
  const health = http.get(`${BASE_URL}/api/clientes`);
  check(health, {
    'API disponible antes de iniciar': (r) => r.status === 200,
  });

  const timestamp = Date.now();

  const remitente = postJson('/api/clientes', {
    nombre: `K6 Remitente ${timestamp}`,
    telefono: '5555-7001',
    direccion: 'Jalapa',
    nit: '1234567-8',
    tipoCliente: 'Remitente',
  });

  const destinatario = postJson('/api/clientes', {
    nombre: `K6 Destinatario ${timestamp}`,
    telefono: '5555-7002',
    direccion: 'Guatemala',
    nit: 'CF',
    tipoCliente: 'Destinatario',
  });

  check(remitente, { 'setup remitente creado': (r) => r.status === 201 });
  check(destinatario, { 'setup destinatario creado': (r) => r.status === 201 });

  const rem = remitente.json();
  const des = destinatario.json();

  const envio = postJson('/api/envios', {
    remitenteId: rem.id,
    destinatarioId: des.id,
    pesoKg: 3.5,
    ubicacionOrigen: 'Oficina Jalapa',
    ubicacionDestino: 'Oficina Guatemala',
    notas: 'Envio creado desde prueba k6',
  });

  check(envio, { 'setup envio creado': (r) => r.status === 201 });

  const envioData = envio.json();

  putJson(`/api/envios/${envioData.id}/estado`, {
    nuevoEstado: 'EnTransito',
    ubicacion: 'Centro de distribucion Jalapa',
    notas: 'Movimiento generado por k6',
  });

  return {
    envioId: envioData.id,
    codigoRastreo: envioData.codigoRastreo,
  };
}

export default function (data) {
  const resClientes = http.get(`${BASE_URL}/api/clientes`);
  check(resClientes, {
    'GET clientes 200': (r) => r.status === 200,
  });

  const resEnvios = http.get(`${BASE_URL}/api/envios`);
  check(resEnvios, {
    'GET envios 200': (r) => r.status === 200,
  });

  const resEnvioId = http.get(`${BASE_URL}/api/envios/${data.envioId}`);
  check(resEnvioId, {
    'GET envio por id 200': (r) => r.status === 200,
  });

  const resRastreo = http.get(`${BASE_URL}/api/envios/rastreo/${data.codigoRastreo}`);
  check(resRastreo, {
    'GET rastreo 200': (r) => r.status === 200,
  });

  const resHistorial = http.get(`${BASE_URL}/api/envios/${data.envioId}/historial`);
  check(resHistorial, {
    'GET historial 200': (r) => r.status === 200,
  });

  const resReporte = http.get(`${BASE_URL}/api/reportes/eficiencia`);
  check(resReporte, {
    'GET reporte eficiencia 200': (r) => r.status === 200,
  });

  sleep(1);
}
