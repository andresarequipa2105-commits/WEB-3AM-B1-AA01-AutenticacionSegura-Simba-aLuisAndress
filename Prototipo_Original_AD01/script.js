/**
 * AUTONEX - SINGLE PAGE APPLICATION (SPA)
 * Archivo Principal de JavaScript (Vanilla JS básico sin frameworks)
 * Controla la navegación dinámica entre secciones, LocalStorage y lógica de negocio.
 */

// =============================================================================
// 1. LLAVES DE LOCALSTORAGE Y DATOS INICIALES (DEMO)
// =============================================================================
const CLAVE_USUARIOS = 'autonex_usuarios';
const CLAVE_SESION = 'autonex_sesion_activa';
const CLAVE_VEHICULOS = 'autonex_vehiculos';
const CLAVE_PEDIDOS = 'autonex_pedidos';

function inicializarDatos() {
  if (!localStorage.getItem(CLAVE_USUARIOS)) {
    const usuariosIniciales = [
      {
        id: 'USR-ADMIN',
        nombre: 'Administrador AUTONEX',
        cedula: '1700000000',
        telefono: '0990001111',
        correo: 'admin@autonex.com',
        clave: 'admin123',
        rol: 'admin',
        estado: 'activo'
      },
      {
        id: 'USR-CLI-1',
        nombre: 'Carlos Mendoza',
        cedula: '1718293847',
        telefono: '0998765432',
        correo: 'carlos.mendoza@email.com',
        clave: 'cliente123',
        rol: 'cliente',
        estado: 'activo'
      },
      {
        id: 'USR-CLI-2',
        nombre: 'María Pérez',
        cedula: '0928374651',
        telefono: '0984561230',
        correo: 'maria.perez@email.com',
        clave: 'cliente123',
        rol: 'cliente',
        estado: 'activo'
      }
    ];
    guardarUsuarios(usuariosIniciales);
  }

  if (!localStorage.getItem(CLAVE_VEHICULOS)) {
    const vehiculosIniciales = [
      {
        id: 'VEH-101',
        clienteId: 'USR-CLI-1',
        marca: 'Toyota',
        modelo: 'Corolla',
        anio: 2021,
        placa: 'PCX-4589',
        tipo: 'Sedán',
        color: 'Blanco'
      },
      {
        id: 'VEH-102',
        clienteId: 'USR-CLI-1',
        marca: 'Chevrolet',
        modelo: 'D-Max 4x4',
        anio: 2023,
        placa: 'TDA-8821',
        tipo: 'Camioneta',
        color: 'Gris'
      },
      {
        id: 'VEH-103',
        clienteId: 'USR-CLI-2',
        marca: 'Hyundai',
        modelo: 'Tucson',
        anio: 2022,
        placa: 'GBN-3342',
        tipo: 'SUV',
        color: 'Azul'
      }
    ];
    guardarVehiculos(vehiculosIniciales);
  }

  if (!localStorage.getItem(CLAVE_PEDIDOS)) {
    const pedidosIniciales = [
      {
        id: 'ATX-1001',
        clienteId: 'USR-CLI-1',
        clienteNombre: 'Carlos Mendoza',
        clienteCedula: '1718293847',
        clienteTelefono: '0998765432',
        clienteCorreo: 'carlos.mendoza@email.com',
        vehiculoTexto: 'Toyota Corolla 2021 [PCX-4589]',
        servicios: ['Mantenimiento Preventivo', 'Sistema Eléctrico y Batería'],
        descripcion: 'Cambio de aceite sintético 5W-30 y revisión del alternador.',
        fecha: '2026-11-10',
        estado: 'En proceso',
        notasTaller: 'El vehículo está en elevador. Se cambiaron filtros y se prueba el alternador.',
        presupuesto: {
          manoObra: 45.00,
          repuestos: 75.00,
          total: 120.00,
          detalle: 'Aceite sintético 5W-30, filtro de aceite y prueba computarizada.'
        }
      },
      {
        id: 'ATX-1002',
        clienteId: 'USR-CLI-1',
        clienteNombre: 'Carlos Mendoza',
        clienteCedula: '1718293847',
        clienteTelefono: '0998765432',
        clienteCorreo: 'carlos.mendoza@email.com',
        vehiculoTexto: 'Chevrolet D-Max 4x4 2023 [TDA-8821]',
        servicios: ['Servicio de Frenos'],
        descripcion: 'Chirrido leve al frenar en bajada.',
        fecha: '2026-10-25',
        estado: 'Finalizado',
        notasTaller: 'Se reemplazaron pastillas delanteras cerámicas y rectificado de discos.',
        presupuesto: {
          manoObra: 40.00,
          repuestos: 80.00,
          total: 120.00,
          detalle: 'Juego de pastillas cerámicas delanteras con garantía escrita.'
        }
      },
      {
        id: 'ATX-1003',
        clienteId: 'USR-CLI-2',
        clienteNombre: 'María Pérez',
        clienteCedula: '0928374651',
        clienteTelefono: '0984561230',
        clienteCorreo: 'maria.perez@email.com',
        vehiculoTexto: 'Hyundai Tucson 2022 [GBN-3342]',
        servicios: ['Diagnóstico Computarizado'],
        descripcion: 'Luz de Check Engine encendida en el tablero.',
        fecha: '2026-11-12',
        estado: 'En revisión',
        notasTaller: 'Escaneando con equipo OBD-II para lectura de códigos DTC.',
        presupuesto: null
      }
    ];
    guardarPedidos(pedidosIniciales);
  }
}

// Helpers de lectura y escritura en LocalStorage
function obtenerUsuarios() {
  return JSON.parse(localStorage.getItem(CLAVE_USUARIOS)) || [];
}

function guardarUsuarios(lista) {
  localStorage.setItem(CLAVE_USUARIOS, JSON.stringify(lista));
}

function obtenerVehiculos() {
  return JSON.parse(localStorage.getItem(CLAVE_VEHICULOS)) || [];
}

function guardarVehiculos(lista) {
  localStorage.setItem(CLAVE_VEHICULOS, JSON.stringify(lista));
}

function obtenerPedidos() {
  return JSON.parse(localStorage.getItem(CLAVE_PEDIDOS)) || [];
}

function guardarPedidos(lista) {
  localStorage.setItem(CLAVE_PEDIDOS, JSON.stringify(lista));
}

function obtenerSesion() {
  const sesion = localStorage.getItem(CLAVE_SESION);
  return sesion ? JSON.parse(sesion) : null;
}

function guardarSesion(usuario) {
  localStorage.setItem(CLAVE_SESION, JSON.stringify(usuario));
}

function cerrarSesion() {
  localStorage.removeItem(CLAVE_SESION);
  alert('Has cerrado sesión correctamente.');
  actualizarBarraNavegacion();
  mostrarSeccion('seccion-inicio');
}

// =============================================================================
// 2. NAVEGACIÓN DINÁMICA DE LA SINGLE PAGE APPLICATION (SPA)
// =============================================================================

/**
 * Función central para alternar las secciones de la SPA sin recargar la página.
 * @param {string} idSeccion - El ID de la etiqueta <section> a mostrar.
 * @param {string} parametroExtra - Valor opcional (ej. servicio a preseleccionar).
 */
function mostrarSeccion(idSeccion, parametroExtra = null) {
  const sesion = obtenerSesion();

  // Control de Acceso: Protección de sección cliente
  if (idSeccion === 'seccion-cliente') {
    if (!sesion || sesion.rol !== 'cliente') {
      alert('Debe iniciar sesión como cliente para acceder a este panel.');
      mostrarSeccion('seccion-login');
      return;
    }
    const nombreBienvenida = document.getElementById('cli-nombre-bienvenida');
    if (nombreBienvenida) nombreBienvenida.innerText = sesion.nombre;
    renderizarVehiculosCliente(sesion.id);
    renderizarSeguimientoCliente(sesion.id);
    renderizarHistorialCliente(sesion.id);
    cargarPerfilCliente(sesion);
  }

  // Control de Acceso: Protección de sección administración
  if (idSeccion === 'seccion-admin') {
    if (!sesion || sesion.rol !== 'admin') {
      alert('Debe iniciar sesión como administrador para acceder a esta consola.');
      mostrarSeccion('seccion-login');
      return;
    }
    const adminNombre = document.getElementById('admin-nombre');
    if (adminNombre) adminNombre.innerText = sesion.nombre;
    renderizarEstadisticasAdmin();
    renderizarTablaClientesAdmin();
    renderizarTablaPedidosAdmin();
  }

  // Preparar formulario de solicitud
  if (idSeccion === 'seccion-solicitar') {
    inicializarFormularioSolicitud();
    if (parametroExtra) {
      const checkboxes = document.querySelectorAll('input[name="servicios"]');
      checkboxes.forEach(cb => {
        cb.checked = cb.value.toLowerCase().includes(parametroExtra.toLowerCase());
      });
    }
  }

  // 1. Ocultar todas las secciones de la SPA
  const todasLasSecciones = document.querySelectorAll('.vista-seccion');
  todasLasSecciones.forEach(sec => {
    sec.style.display = 'none';
  });

  // 2. Mostrar la sección seleccionada
  const seccionObjetivo = document.getElementById(idSeccion);
  if (seccionObjetivo) {
    seccionObjetivo.style.display = 'block';
  }

  // 3. Actualizar la barra de navegación y el menú activo
  actualizarMenuActivo(idSeccion);
  actualizarBarraNavegacion();

  // 4. Subir la vista al inicio suavemente
  window.scrollTo({ top: 0, behavior: 'smooth' });
}

// Navegar a la sección de servicios en el inicio
function irAServicios() {
  mostrarSeccion('seccion-inicio');
  setTimeout(() => {
    const el = document.getElementById('servicios');
    if (el) el.scrollIntoView({ behavior: 'smooth' });
  }, 100);
}

// Actualizar clase activa en enlaces del menú superior
function actualizarMenuActivo(idSeccionActiva) {
  const linkInicio = document.getElementById('nav-link-inicio');
  const linkSolicitar = document.getElementById('nav-link-solicitar');

  if (linkInicio) linkInicio.classList.remove('active');
  if (linkSolicitar) linkSolicitar.classList.remove('active');

  if (idSeccionActiva === 'seccion-inicio' && linkInicio) {
    linkInicio.classList.add('active');
  } else if (idSeccionActiva === 'seccion-solicitar' && linkSolicitar) {
    linkSolicitar.classList.add('active');
  }
}

// Actualizar botones de login / perfil en el encabezado
function actualizarBarraNavegacion() {
  const contenedor = document.getElementById('nav-auth-actions');
  if (!contenedor) return;

  const sesion = obtenerSesion();
  if (sesion) {
    if (sesion.rol === 'admin') {
      contenedor.innerHTML = `
        <button type="button" onclick="mostrarSeccion('seccion-admin')" class="btn btn-outline btn-sm">Panel Admin (${sesion.nombre.split(' ')[0]})</button>
        <button type="button" onclick="cerrarSesion()" class="btn btn-danger btn-sm" style="margin-left: 6px;">Salir</button>
      `;
    } else {
      contenedor.innerHTML = `
        <button type="button" onclick="mostrarSeccion('seccion-cliente')" class="btn btn-outline btn-sm">Mi Cuenta (${sesion.nombre.split(' ')[0]})</button>
        <button type="button" onclick="cerrarSesion()" class="btn btn-danger btn-sm" style="margin-left: 6px;">Salir</button>
      `;
    }
  } else {
    contenedor.innerHTML = `
      <button type="button" onclick="mostrarSeccion('seccion-login')" class="btn btn-primary btn-sm">Iniciar Sesión</button>
    `;
  }
}

// Helpers para Ventanas Modales
function abrirModal(idModal) {
  const modal = document.getElementById(idModal);
  if (modal) modal.classList.add('active');
}

function cerrarModal(idModal) {
  const modal = document.getElementById(idModal);
  if (modal) modal.classList.remove('active');
}

// =============================================================================
// 3. INICIALIZACIÓN DE FORMULARIOS Y EVENTOS DE LA SPA
// =============================================================================
document.addEventListener('DOMContentLoaded', () => {
  inicializarDatos();
  actualizarBarraNavegacion();

  // Configuración de pestañas internas (Tabs) en todas las secciones
  const todosLosTabBtns = document.querySelectorAll('.tabs-nav .tab-btn');
  todosLosTabBtns.forEach(btn => {
    btn.addEventListener('click', () => {
      const parentNav = btn.parentElement;
      parentNav.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
      btn.classList.add('active');

      const targetId = btn.getAttribute('data-target');
      if (targetId) {
        const contenedor = btn.closest('.vista-seccion');
        if (contenedor) {
          contenedor.querySelectorAll('.tab-content').forEach(c => c.classList.remove('active'));
          const targetContent = document.getElementById(targetId);
          if (targetContent) targetContent.classList.add('active');
        }
      }
    });
  });

  // Configuración de formularios específicos
  configurarEventosLogin();
  configurarEventosSolicitud();
  configurarEventosCliente();
  configurarEventosAdmin();
});

// =============================================================================
// 4. LÓGICA DE INICIO DE SESIÓN Y REGISTRO (seccion-login)
// =============================================================================
function configurarEventosLogin() {
  const tabLoginBtn = document.getElementById('tab-btn-login');
  const tabRegBtn = document.getElementById('tab-btn-registro');
  const formLogin = document.getElementById('form-login');
  const formRegistro = document.getElementById('form-registro');

  if (tabLoginBtn && tabRegBtn) {
    tabLoginBtn.addEventListener('click', () => {
      tabLoginBtn.classList.add('active');
      tabRegBtn.classList.remove('active');
      if (formLogin) formLogin.style.display = 'block';
      if (formRegistro) formRegistro.style.display = 'none';
    });

    tabRegBtn.addEventListener('click', () => {
      tabRegBtn.classList.add('active');
      tabLoginBtn.classList.remove('active');
      if (formRegistro) formRegistro.style.display = 'block';
      if (formLogin) formLogin.style.display = 'none';
    });
  }

  // Enviar Login
  if (formLogin) {
    formLogin.addEventListener('submit', (e) => {
      e.preventDefault();
      const correo = document.getElementById('login-correo').value.trim().toLowerCase();
      const clave = document.getElementById('login-clave').value;

      const usuarios = obtenerUsuarios();
      const usuario = usuarios.find(u => u.correo.toLowerCase() === correo && u.clave === clave);

      if (!usuario) {
        alert('Correo o contraseña incorrectos.');
        return;
      }

      if (usuario.estado === 'inactivo') {
        alert('Esta cuenta se encuentra inactiva. Contacte al administrador.');
        return;
      }

      guardarSesion(usuario);
      formLogin.reset();
      alert('¡Bienvenido, ' + usuario.nombre + '!');

      if (usuario.rol === 'admin') {
        mostrarSeccion('seccion-admin');
      } else {
        mostrarSeccion('seccion-cliente');
      }
    });
  }

  // Enviar Registro
  if (formRegistro) {
    formRegistro.addEventListener('submit', (e) => {
      e.preventDefault();
      const nombre = document.getElementById('reg-nombre').value.trim();
      const cedula = document.getElementById('reg-cedula').value.trim();
      const telefono = document.getElementById('reg-telefono').value.trim();
      const correo = document.getElementById('reg-correo').value.trim().toLowerCase();
      const clave = document.getElementById('reg-clave').value;

      if (!nombre || !cedula || !telefono || !correo || !clave) {
        alert('Por favor complete todos los campos.');
        return;
      }

      if (cedula.length !== 10 || isNaN(cedula)) {
        alert('La cédula debe contener exactamente 10 dígitos numéricos.');
        return;
      }

      if (clave.length < 6) {
        alert('La contraseña debe tener al menos 6 caracteres.');
        return;
      }

      const usuarios = obtenerUsuarios();
      if (usuarios.some(u => u.correo.toLowerCase() === correo)) {
        alert('Ya existe una cuenta con este correo electrónico.');
        return;
      }

      if (usuarios.some(u => u.cedula === cedula)) {
        alert('Ya existe una cuenta con este número de cédula.');
        return;
      }

      const nuevoUsuario = {
        id: 'USR-CLI-' + Date.now(),
        nombre,
        cedula,
        telefono,
        correo,
        clave,
        rol: 'cliente',
        estado: 'activo'
      };

      usuarios.push(nuevoUsuario);
      guardarUsuarios(usuarios);
      guardarSesion(nuevoUsuario);

      formRegistro.reset();
      alert('¡Registro exitoso! Bienvenido a AUTONEX.');
      mostrarSeccion('seccion-cliente');
    });
  }
}

// =============================================================================
// 5. LÓGICA DEL FORMULARIO DE SOLICITUD (seccion-solicitar)
// =============================================================================
function inicializarFormularioSolicitud() {
  const sesion = obtenerSesion();
  const selectVehiculo = document.getElementById('sol-vehiculo-select');
  const boxNuevoVehiculo = document.getElementById('sol-nuevo-vehiculo-box');

  if (sesion && sesion.rol === 'cliente') {
    if (document.getElementById('sol-nombre')) document.getElementById('sol-nombre').value = sesion.nombre;
    if (document.getElementById('sol-cedula')) document.getElementById('sol-cedula').value = sesion.cedula;
    if (document.getElementById('sol-telefono')) document.getElementById('sol-telefono').value = sesion.telefono;
    if (document.getElementById('sol-correo')) document.getElementById('sol-correo').value = sesion.correo;

    const vehiculos = obtenerVehiculos().filter(v => v.clienteId === sesion.id);
    if (vehiculos.length > 0 && selectVehiculo) {
      selectVehiculo.parentElement.style.display = 'block';
      selectVehiculo.innerHTML = '<option value="">-- Seleccione uno de sus vehículos --</option>';
      vehiculos.forEach(v => {
        selectVehiculo.innerHTML += `
          <option value="${v.marca} ${v.modelo} ${v.anio} [${v.placa}]">
            ${v.marca} ${v.modelo} (${v.anio}) - Placa: ${v.placa}
          </option>
        `;
      });
      selectVehiculo.innerHTML += '<option value="OTRO">-- Registrar otro vehículo --</option>';

      selectVehiculo.onchange = () => {
        if (selectVehiculo.value === 'OTRO' || selectVehiculo.value === '') {
          boxNuevoVehiculo.style.display = 'block';
        } else {
          boxNuevoVehiculo.style.display = 'none';
        }
      };
      boxNuevoVehiculo.style.display = 'none';
    } else {
      if (selectVehiculo) selectVehiculo.parentElement.style.display = 'none';
      if (boxNuevoVehiculo) boxNuevoVehiculo.style.display = 'block';
    }
  } else {
    if (selectVehiculo) selectVehiculo.parentElement.style.display = 'none';
    if (boxNuevoVehiculo) boxNuevoVehiculo.style.display = 'block';
  }
}

function configurarEventosSolicitud() {
  const form = document.getElementById('form-solicitud');
  if (!form) return;

  form.addEventListener('submit', (e) => {
    e.preventDefault();
    const sesion = obtenerSesion();
    const selectVehiculo = document.getElementById('sol-vehiculo-select');
    const boxNuevoVehiculo = document.getElementById('sol-nuevo-vehiculo-box');

    const nombre = document.getElementById('sol-nombre').value.trim();
    const cedula = document.getElementById('sol-cedula').value.trim();
    const telefono = document.getElementById('sol-telefono').value.trim();
    const correo = document.getElementById('sol-correo').value.trim().toLowerCase();
    const fecha = document.getElementById('sol-fecha').value;
    const descripcion = document.getElementById('sol-descripcion').value.trim();

    if (!nombre || !cedula || !telefono || !correo || !fecha || !descripcion) {
      alert('Por favor complete todos los datos requeridos.');
      return;
    }

    if (cedula.length !== 10 || isNaN(cedula)) {
      alert('La cédula debe tener exactamente 10 dígitos numéricos.');
      return;
    }

    let vehiculoTexto = '';
    if (selectVehiculo && selectVehiculo.value && selectVehiculo.value !== 'OTRO' && selectVehiculo.parentElement.style.display !== 'none') {
      vehiculoTexto = selectVehiculo.value;
    } else {
      const marca = document.getElementById('sol-veh-marca').value.trim();
      const modelo = document.getElementById('sol-veh-modelo').value.trim();
      const anio = document.getElementById('sol-veh-anio').value.trim();
      const placa = document.getElementById('sol-veh-placa').value.trim().toUpperCase();

      if (!marca || !modelo || !anio || !placa) {
        alert('Por favor complete la marca, modelo, año y placa del automóvil.');
        return;
      }
      vehiculoTexto = `${marca} ${modelo} ${anio} [${placa}]`;

      // Si hay cliente en sesión, registrar el vehículo nuevo en su cuenta
      if (sesion && sesion.rol === 'cliente') {
        const vehiculos = obtenerVehiculos();
        vehiculos.push({
          id: 'VEH-' + Date.now(),
          clienteId: sesion.id,
          marca,
          modelo,
          anio: parseInt(anio),
          placa,
          tipo: document.getElementById('sol-veh-tipo').value || 'Sedán',
          color: 'No especificado'
        });
        guardarVehiculos(vehiculos);
      }
    }

    const serviciosCheckboxes = document.querySelectorAll('input[name="servicios"]:checked');
    if (serviciosCheckboxes.length === 0) {
      alert('Debe marcar al menos un servicio mecánico requerido.');
      return;
    }
    const serviciosSeleccionados = Array.from(serviciosCheckboxes).map(c => c.value);

    // Si es visitante, crearle cuenta automática o vincularla
    let clienteId = sesion ? sesion.id : null;
    if (!clienteId) {
      const usuarios = obtenerUsuarios();
      let usuarioExistente = usuarios.find(u => u.correo.toLowerCase() === correo);
      if (!usuarioExistente) {
        usuarioExistente = {
          id: 'USR-CLI-' + Date.now(),
          nombre,
          cedula,
          telefono,
          correo,
          clave: 'autonex123',
          rol: 'cliente',
          estado: 'activo'
        };
        usuarios.push(usuarioExistente);
        guardarUsuarios(usuarios);
      }
      clienteId = usuarioExistente.id;
      guardarSesion(usuarioExistente);
    }

    // Crear el nuevo pedido
    const nuevoId = 'ATX-' + Math.floor(1000 + Math.random() * 9000);
    const nuevoPedido = {
      id: nuevoId,
      clienteId: clienteId,
      clienteNombre: nombre,
      clienteCedula: cedula,
      clienteTelefono: telefono,
      clienteCorreo: correo,
      vehiculoTexto: vehiculoTexto,
      servicios: serviciosSeleccionados,
      descripcion: descripcion,
      fecha: fecha,
      estado: 'Pendiente',
      notasTaller: 'Solicitud recibida en la plataforma. En espera de inspección técnica en bahía.',
      presupuesto: null
    };

    const pedidos = obtenerPedidos();
    pedidos.unshift(nuevoPedido);
    guardarPedidos(pedidos);

    form.reset();
    alert('¡Solicitud registrada con éxito!\nNúmero de Orden: ' + nuevoId + '\nSu pedido ya figura en su portal.');
    mostrarSeccion('seccion-cliente');
  });
}

// =============================================================================
// 6. LÓGICA DEL PORTAL DEL CLIENTE (seccion-cliente)
// =============================================================================
function configurarEventosCliente() {
  // Formulario nuevo vehículo
  const formVehiculo = document.getElementById('form-nuevo-vehiculo');
  if (formVehiculo) {
    formVehiculo.addEventListener('submit', (e) => {
      e.preventDefault();
      const sesion = obtenerSesion();
      if (!sesion) return;

      const marca = document.getElementById('veh-marca').value.trim();
      const modelo = document.getElementById('veh-modelo').value.trim();
      const anio = document.getElementById('veh-anio').value.trim();
      const placa = document.getElementById('veh-placa').value.trim().toUpperCase();
      const tipo = document.getElementById('veh-tipo').value;
      const color = document.getElementById('veh-color').value.trim() || 'No especificado';

      if (!marca || !modelo || !anio || !placa) {
        alert('Por favor complete todos los datos requeridos.');
        return;
      }

      const vehiculos = obtenerVehiculos();
      if (vehiculos.some(v => v.placa === placa)) {
        alert('Esta placa ya está registrada en el sistema.');
        return;
      }

      vehiculos.push({
        id: 'VEH-' + Date.now(),
        clienteId: sesion.id,
        marca,
        modelo,
        anio: parseInt(anio),
        placa,
        tipo,
        color
      });

      guardarVehiculos(vehiculos);
      formVehiculo.reset();
      alert('Vehículo registrado correctamente.');
      renderizarVehiculosCliente(sesion.id);
    });
  }

  // Formulario actualizar perfil
  const formPerfil = document.getElementById('form-perfil');
  if (formPerfil) {
    formPerfil.addEventListener('submit', (e) => {
      e.preventDefault();
      const sesion = obtenerSesion();
      if (!sesion) return;

      const nombre = document.getElementById('perfil-nombre').value.trim();
      const telefono = document.getElementById('perfil-telefono').value.trim();
      const nuevaClave = document.getElementById('perfil-clave').value;

      if (!nombre || !telefono) {
        alert('Nombre y teléfono no pueden estar vacíos.');
        return;
      }

      const usuarios = obtenerUsuarios();
      const index = usuarios.findIndex(u => u.id === sesion.id);
      if (index !== -1) {
        usuarios[index].nombre = nombre;
        usuarios[index].telefono = telefono;
        if (nuevaClave && nuevaClave.length >= 6) {
          usuarios[index].clave = nuevaClave;
        }
        guardarUsuarios(usuarios);
        guardarSesion(usuarios[index]);
        alert('Datos personales actualizados correctamente.');
        document.getElementById('cli-nombre-bienvenida').innerText = nombre;
        actualizarBarraNavegacion();
      }
    });
  }
}

// 1. Renderizar Mis Vehículos
function renderizarVehiculosCliente(clienteId) {
  const container = document.getElementById('lista-vehiculos');
  if (!container) return;

  const vehiculos = obtenerVehiculos().filter(v => v.clienteId === clienteId);
  if (vehiculos.length === 0) {
    container.innerHTML = '<p style="color: var(--color-texto-secundario); padding: 15px;">No tienes vehículos registrados en tu cuenta.</p>';
    return;
  }

  let html = '<div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(240px, 1fr)); gap: 15px;">';
  vehiculos.forEach(v => {
    html += `
      <div style="border: 1px solid var(--color-borde); border-radius: var(--radio-borde); padding: 15px; background: #FFFFFF;">
        <span class="badge badge-proceso">${v.tipo}</span>
        <h4 style="margin: 8px 0 4px 0; color: var(--color-primario);">${v.marca} ${v.modelo}</h4>
        <p style="font-size: 13px; color: var(--color-texto-secundario); margin-bottom: 4px;">Año: <strong>${v.anio}</strong> | Color: ${v.color}</p>
        <p style="font-size: 14px; font-weight: bold; margin-bottom: 12px; font-family: monospace;">Placa: ${v.placa}</p>
        <div style="display: flex; gap: 8px;">
          <button type="button" onclick="mostrarSeccion('seccion-solicitar')" class="btn btn-primary btn-sm">Solicitar Servicio</button>
          <button type="button" onclick="eliminarVehiculoCliente('${v.id}')" class="btn btn-danger btn-sm">Eliminar</button>
        </div>
      </div>
    `;
  });
  html += '</div>';
  container.innerHTML = html;
}

function eliminarVehiculoCliente(idVehiculo) {
  if (confirm('¿Seguro que deseas eliminar este vehículo de tu cuenta?')) {
    const vehiculos = obtenerVehiculos().filter(v => v.id !== idVehiculo);
    guardarVehiculos(vehiculos);
    const sesion = obtenerSesion();
    if (sesion) renderizarVehiculosCliente(sesion.id);
  }
}

// 2. Renderizar Seguimiento de Pedidos
function renderizarSeguimientoCliente(clienteId) {
  const container = document.getElementById('lista-seguimiento');
  if (!container) return;

  const pedidos = obtenerPedidos().filter(p => p.clienteId === clienteId);
  if (pedidos.length === 0) {
    container.innerHTML = '<p style="color: var(--color-texto-secundario); padding: 15px;">No tienes solicitudes de mantenimiento registradas actualmente.</p>';
    return;
  }

  let html = '';
  pedidos.forEach(p => {
    html += `
      <div class="card" style="border-left: 4px solid var(--color-primario); margin-bottom: 20px;">
        <div class="card-header">
          <div>
            <strong style="font-size: 1.1rem; color: var(--color-primario);">${p.id}</strong>
            <span style="font-size: 13px; color: var(--color-texto-secundario); margin-left: 10px;">Fecha: ${p.fecha}</span>
          </div>
          <div>
            ${obtenerBadgeEstado(p.estado)}
          </div>
        </div>

        <div style="margin-bottom: 15px;">
          <p style="font-size: 13px; color: var(--color-texto-secundario); margin-bottom: 2px;">Vehículo:</p>
          <strong style="color: var(--color-texto);">${p.vehiculoTexto}</strong>
        </div>

        <div style="margin-bottom: 15px;">
          <p style="font-size: 13px; color: var(--color-texto-secundario); margin-bottom: 2px;">Servicios Solicitados:</p>
          <span style="color: var(--color-primario); font-weight: 600;">${p.servicios.join(', ')}</span>
        </div>

        <!-- Stepper de 5 Etapas -->
        ${generarStepperHTML(p.estado)}

        <!-- Reporte Técnico del Taller -->
        <div style="background-color: #F8FAFC; border: 1px solid var(--color-borde); padding: 12px; border-radius: var(--radio-borde); margin-top: 15px;">
          <strong style="font-size: 13px; color: var(--color-texto); display: block; margin-bottom: 3px;">Reporte Técnico del Taller:</strong>
          <p style="font-size: 13px; color: var(--color-texto-secundario);">${p.notasTaller || 'En espera de inspección técnica en bahía.'}</p>
        </div>

        <!-- Presupuesto si fue emitido -->
        ${p.presupuesto ? `
          <div style="margin-top: 15px; padding: 12px; background-color: #F0FDF4; border: 1px solid #BBF7D0; border-radius: var(--radio-borde);">
            <div style="display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 8px;">
              <div>
                <strong style="color: #166534; font-size: 14px;">Presupuesto Emitido:</strong>
                <p style="font-size: 12px; color: #15803D;">${p.presupuesto.detalle}</p>
              </div>
              <div style="text-align: right;">
                <span style="font-size: 1.2rem; font-weight: 800; color: #166534;">$${p.presupuesto.total.toFixed(2)}</span>
                <span style="display: block; font-size: 11px; color: #15803D;">Mano de obra: $${p.presupuesto.manoObra.toFixed(2)} | Repuestos: $${p.presupuesto.repuestos.toFixed(2)}</span>
              </div>
            </div>
          </div>
        ` : ''}
      </div>
    `;
  });

  container.innerHTML = html;
}

function generarStepperHTML(estadoActual) {
  const etapas = [
    'Solicitud recibida',
    'En revisión',
    'Aprobado',
    'En proceso',
    'Finalizado'
  ];

  let indiceActual = 0;
  if (estadoActual === 'Pendiente') indiceActual = 0;
  else if (estadoActual === 'En revisión') indiceActual = 1;
  else if (estadoActual === 'Aprobado') indiceActual = 2;
  else if (estadoActual === 'En proceso') indiceActual = 3;
  else if (estadoActual === 'Finalizado') indiceActual = 4;

  let html = '<div class="stepper-container">';
  etapas.forEach((etapa, idx) => {
    let clase = '';
    if (idx < indiceActual) clase = 'completed';
    else if (idx === indiceActual) clase = 'active';

    html += `
      <div class="step-item ${clase}">
        <div class="step-circle">${idx < indiceActual ? '✓' : (idx + 1)}</div>
        <div class="step-text">${etapa}</div>
      </div>
    `;
  });
  html += '</div>';
  return html;
}

// 3. Renderizar Historial en Tabla
function renderizarHistorialCliente(clienteId) {
  const tbody = document.getElementById('tabla-historial-body');
  if (!tbody) return;

  const pedidos = obtenerPedidos().filter(p => p.clienteId === clienteId);
  if (pedidos.length === 0) {
    tbody.innerHTML = '<tr><td colspan="6" style="text-align: center; color: var(--color-texto-secundario); padding: 20px;">Sin historial de servicios.</td></tr>';
    return;
  }

  let html = '';
  pedidos.forEach(p => {
    const totalPresupuesto = p.presupuesto ? `$${p.presupuesto.total.toFixed(2)}` : 'En cotización';
    html += `
      <tr>
        <td><strong>${p.id}</strong></td>
        <td>${p.fecha}</td>
        <td>${p.vehiculoTexto}</td>
        <td>${p.servicios.join(', ')}</td>
        <td>${obtenerBadgeEstado(p.estado)}</td>
        <td><strong>${totalPresupuesto}</strong></td>
      </tr>
    `;
  });
  tbody.innerHTML = html;
}

// 4. Cargar Perfil
function cargarPerfilCliente(cliente) {
  if (document.getElementById('perfil-nombre')) {
    document.getElementById('perfil-nombre').value = cliente.nombre;
    document.getElementById('perfil-cedula').value = cliente.cedula;
    document.getElementById('perfil-correo').value = cliente.correo;
    document.getElementById('perfil-telefono').value = cliente.telefono;
  }
}

function obtenerBadgeEstado(estado) {
  const est = estado ? estado.toLowerCase() : '';
  if (est.includes('pendiente')) return `<span class="badge badge-pendiente">Pendiente</span>`;
  if (est.includes('revisión') || est.includes('revision')) return `<span class="badge badge-revision">En revisión</span>`;
  if (est.includes('aprobado')) return `<span class="badge badge-aprobado">Aprobado</span>`;
  if (est.includes('proceso')) return `<span class="badge badge-proceso">En proceso</span>`;
  if (est.includes('finalizado')) return `<span class="badge badge-finalizado">Finalizado</span>`;
  if (est.includes('cancelado')) return `<span class="badge badge-cancelado">Cancelado</span>`;
  return `<span class="badge badge-pendiente">${estado}</span>`;
}

// =============================================================================
// 7. LÓGICA DEL PANEL DE ADMINISTRACIÓN (seccion-admin)
// =============================================================================
function configurarEventosAdmin() {
  const searchClientes = document.getElementById('search-clientes');
  if (searchClientes) {
    searchClientes.addEventListener('input', () => renderizarTablaClientesAdmin(searchClientes.value));
  }

  const searchPedidos = document.getElementById('search-pedidos');
  if (searchPedidos) {
    searchPedidos.addEventListener('input', () => renderizarTablaPedidosAdmin(searchPedidos.value));
  }

  // Formulario nuevo cliente manual
  const formNuevoCliente = document.getElementById('form-admin-nuevo-cliente');
  if (formNuevoCliente) {
    formNuevoCliente.addEventListener('submit', (e) => {
      e.preventDefault();
      const nombre = document.getElementById('adm-cli-nombre').value.trim();
      const cedula = document.getElementById('adm-cli-cedula').value.trim();
      const telefono = document.getElementById('adm-cli-telefono').value.trim();
      const correo = document.getElementById('adm-cli-correo').value.trim().toLowerCase();
      const clave = document.getElementById('adm-cli-clave').value.trim() || 'cliente123';

      if (!nombre || !cedula || !telefono || !correo) {
        alert('Complete todos los campos del cliente.');
        return;
      }

      const usuarios = obtenerUsuarios();
      if (usuarios.some(u => u.correo.toLowerCase() === correo)) {
        alert('Este correo ya está registrado.');
        return;
      }

      usuarios.push({
        id: 'USR-CLI-' + Date.now(),
        nombre,
        cedula,
        telefono,
        correo,
        clave,
        rol: 'cliente',
        estado: 'activo'
      });

      guardarUsuarios(usuarios);
      formNuevoCliente.reset();
      cerrarModal('modal-nuevo-cliente');
      alert('Cliente creado exitosamente.');
      renderizarEstadisticasAdmin();
      renderizarTablaClientesAdmin();
    });
  }

  // Formulario cambiar estado de orden
  const formEstado = document.getElementById('form-cambiar-estado');
  if (formEstado) {
    formEstado.addEventListener('submit', (e) => {
      e.preventDefault();
      const idPedido = document.getElementById('modal-estado-id').value;
      const nuevoEstado = document.getElementById('select-nuevo-estado').value;
      const notas = document.getElementById('modal-estado-notas').value.trim();

      const pedidos = obtenerPedidos();
      const index = pedidos.findIndex(p => p.id === idPedido);
      if (index !== -1) {
        pedidos[index].estado = nuevoEstado;
        if (notas) {
          pedidos[index].notasTaller = notas;
        }
        guardarPedidos(pedidos);
        cerrarModal('modal-estado-orden');
        alert('Estado de la orden actualizado a: ' + nuevoEstado);
        renderizarEstadisticasAdmin();
        renderizarTablaPedidosAdmin();
      }
    });
  }

  // Formulario emitir presupuesto
  const formPresupuesto = document.getElementById('form-emitir-presupuesto');
  if (formPresupuesto) {
    formPresupuesto.addEventListener('submit', (e) => {
      e.preventDefault();
      const idPedido = document.getElementById('modal-pres-id').value;
      const manoObra = parseFloat(document.getElementById('pres-mano-obra').value) || 0;
      const repuestos = parseFloat(document.getElementById('pres-repuestos').value) || 0;
      const detalle = document.getElementById('pres-detalle').value.trim();

      const total = manoObra + repuestos;

      const pedidos = obtenerPedidos();
      const index = pedidos.findIndex(p => p.id === idPedido);
      if (index !== -1) {
        pedidos[index].presupuesto = {
          manoObra,
          repuestos,
          total,
          detalle: detalle || 'Mano de obra y repuestos automotrices garantizados.'
        };
        guardarPedidos(pedidos);
        cerrarModal('modal-presupuesto');
        alert('Presupuesto de $' + total.toFixed(2) + ' emitido correctamente.');
        renderizarTablaPedidosAdmin();
      }
    });
  }
}

// Estadísticas Admin
function renderizarEstadisticasAdmin() {
  const usuarios = obtenerUsuarios().filter(u => u.rol === 'cliente');
  const vehiculos = obtenerVehiculos();
  const pedidos = obtenerPedidos();

  const pendientes = pedidos.filter(p => p.estado === 'Pendiente' || p.estado === 'En revisión').length;
  const enProceso = pedidos.filter(p => p.estado === 'En proceso' || p.estado === 'Aprobado').length;
  const finalizados = pedidos.filter(p => p.estado === 'Finalizado').length;

  if (document.getElementById('stat-clientes')) document.getElementById('stat-clientes').innerText = usuarios.length;
  if (document.getElementById('stat-vehiculos')) document.getElementById('stat-vehiculos').innerText = vehiculos.length;
  if (document.getElementById('stat-pedidos')) document.getElementById('stat-pedidos').innerText = pedidos.length;
  if (document.getElementById('stat-pendientes')) document.getElementById('stat-pendientes').innerText = pendientes;
  if (document.getElementById('stat-proceso')) document.getElementById('stat-proceso').innerText = enProceso;
  if (document.getElementById('stat-finalizados')) document.getElementById('stat-finalizados').innerText = finalizados;
}

// Tabla de Clientes
function renderizarTablaClientesAdmin(filtro = '') {
  const tbody = document.getElementById('tabla-clientes-body');
  if (!tbody) return;

  let clientes = obtenerUsuarios().filter(u => u.rol === 'cliente');
  if (filtro) {
    const f = filtro.toLowerCase();
    clientes = clientes.filter(c => 
      c.nombre.toLowerCase().includes(f) || 
      c.cedula.includes(f) || 
      c.correo.toLowerCase().includes(f)
    );
  }

  if (clientes.length === 0) {
    tbody.innerHTML = '<tr><td colspan="7" style="text-align: center; color: var(--color-texto-secundario); padding: 15px;">No se encontraron clientes.</td></tr>';
    return;
  }

  let html = '';
  clientes.forEach(c => {
    const vehiculosCount = obtenerVehiculos().filter(v => v.clienteId === c.id).length;
    const badgeEstado = c.estado === 'activo' ? '<span class="badge badge-aprobado">Activo</span>' : '<span class="badge badge-cancelado">Inactivo</span>';
    html += `
      <tr>
        <td><strong>${c.nombre}</strong></td>
        <td>${c.cedula}</td>
        <td>${c.correo}</td>
        <td>${c.telefono}</td>
        <td>${vehiculosCount} auto(s)</td>
        <td>${badgeEstado}</td>
        <td>
          <button type="button" onclick="alternarEstadoCliente('${c.id}')" class="btn btn-secondary btn-sm">${c.estado === 'activo' ? 'Desactivar' : 'Activar'}</button>
          <button type="button" onclick="eliminarClienteAdmin('${c.id}')" class="btn btn-danger btn-sm" style="margin-left: 4px;">Eliminar</button>
        </td>
      </tr>
    `;
  });
  tbody.innerHTML = html;
}

function alternarEstadoCliente(id) {
  const usuarios = obtenerUsuarios();
  const index = usuarios.findIndex(u => u.id === id);
  if (index !== -1) {
    usuarios[index].estado = usuarios[index].estado === 'activo' ? 'inactivo' : 'activo';
    guardarUsuarios(usuarios);
    renderizarTablaClientesAdmin();
  }
}

function eliminarClienteAdmin(id) {
  if (confirm('¿Seguro que deseas eliminar este cliente y sus vehículos?')) {
    const usuarios = obtenerUsuarios().filter(u => u.id !== id);
    guardarUsuarios(usuarios);
    const vehiculos = obtenerVehiculos().filter(v => v.clienteId !== id);
    guardarVehiculos(vehiculos);
    renderizarEstadisticasAdmin();
    renderizarTablaClientesAdmin();
  }
}

// Tabla de Pedidos
function renderizarTablaPedidosAdmin(filtro = '') {
  const tbody = document.getElementById('tabla-pedidos-body');
  if (!tbody) return;

  let pedidos = obtenerPedidos();
  if (filtro) {
    const f = filtro.toLowerCase();
    pedidos = pedidos.filter(p => 
      p.id.toLowerCase().includes(f) ||
      p.clienteNombre.toLowerCase().includes(f) ||
      p.vehiculoTexto.toLowerCase().includes(f) ||
      p.estado.toLowerCase().includes(f)
    );
  }

  if (pedidos.length === 0) {
    tbody.innerHTML = '<tr><td colspan="8" style="text-align: center; color: var(--color-texto-secundario); padding: 15px;">No se encontraron órdenes de mantenimiento.</td></tr>';
    return;
  }

  let html = '';
  pedidos.forEach(p => {
    const totalPresupuesto = p.presupuesto ? `$${p.presupuesto.total.toFixed(2)}` : 'Sin presupuesto';
    html += `
      <tr>
        <td><strong>${p.id}</strong></td>
        <td>${p.fecha}</td>
        <td>${p.clienteNombre}<br><small style="color:var(--color-texto-secundario);">${p.clienteTelefono}</small></td>
        <td>${p.vehiculoTexto}</td>
        <td>${p.servicios.join(', ')}</td>
        <td>${obtenerBadgeEstado(p.estado)}</td>
        <td><strong>${totalPresupuesto}</strong></td>
        <td>
          <button type="button" onclick="abrirModalCambiarEstado('${p.id}')" class="btn btn-outline btn-sm">Estado</button>
          <button type="button" onclick="abrirModalPresupuesto('${p.id}')" class="btn btn-primary btn-sm" style="margin-left: 4px;">Presupuesto</button>
        </td>
      </tr>
    `;
  });
  tbody.innerHTML = html;
}

function abrirModalCambiarEstado(idPedido) {
  const pedido = obtenerPedidos().find(p => p.id === idPedido);
  if (!pedido) return;

  document.getElementById('modal-estado-id').value = pedido.id;
  document.getElementById('modal-estado-id-texto').innerText = pedido.id;
  document.getElementById('select-nuevo-estado').value = pedido.estado;
  document.getElementById('modal-estado-notas').value = pedido.notasTaller || '';

  abrirModal('modal-estado-orden');
}

function abrirModalPresupuesto(idPedido) {
  const pedido = obtenerPedidos().find(p => p.id === idPedido);
  if (!pedido) return;

  document.getElementById('modal-pres-id').value = pedido.id;
  document.getElementById('modal-pres-id-texto').innerText = pedido.id;
  document.getElementById('modal-pres-vehiculo-texto').innerText = pedido.vehiculoTexto;

  if (pedido.presupuesto) {
    document.getElementById('pres-mano-obra').value = pedido.presupuesto.manoObra;
    document.getElementById('pres-repuestos').value = pedido.presupuesto.repuestos;
    document.getElementById('pres-detalle').value = pedido.presupuesto.detalle;
    calcularTotalPresupuesto();
  } else {
    document.getElementById('pres-mano-obra').value = '40.00';
    document.getElementById('pres-repuestos').value = '60.00';
    document.getElementById('pres-detalle').value = pedido.servicios.join(', ') + ' con repuestos originales.';
    calcularTotalPresupuesto();
  }

  abrirModal('modal-presupuesto');
}

function calcularTotalPresupuesto() {
  const mo = parseFloat(document.getElementById('pres-mano-obra').value) || 0;
  const rep = parseFloat(document.getElementById('pres-repuestos').value) || 0;
  const total = mo + rep;
  const totalEl = document.getElementById('pres-total');
  if (totalEl) totalEl.innerText = '$' + total.toFixed(2);
}
