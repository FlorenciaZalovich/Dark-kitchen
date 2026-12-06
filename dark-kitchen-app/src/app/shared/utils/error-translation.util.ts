const errorMap: Record<string, string> = {
  'Invalid credentials.': 'Credenciales inválidas.',
  'Email already registered.': 'El email ya está registrado.',
  'User not found.': 'Usuario no encontrado.',
  'User cannot perform this action on itself.': 'No podés realizar esta acción sobre tu propio usuario.',
  'Password cannot be empty.': 'La contraseña no puede estar vacía.',
  'Password must be between 15 and 25 characters.': 'La contraseña debe tener entre 15 y 25 caracteres.',
  'Password must contain at least one uppercase letter.': 'La contraseña debe tener al menos una mayúscula.',
  'Password must contain at least one lowercase letter.': 'La contraseña debe tener al menos una minúscula.',
  'Password must contain at least one number.': 'La contraseña debe tener al menos un número.',
  'Password must contain at least one symbol.': 'La contraseña debe tener al menos un símbolo.',
  'Password must not contain numeric sequences.': 'La contraseña no debe contener secuencias numéricas.',
  'Email is not valid.': 'El email no es válido.',
  'Phone is not valid.': 'El teléfono no es válido.',
  'Product not found.': 'Producto no encontrado.',
  'Product code already exists.': 'El código de producto ya existe.',
  'Product must be active to be created.': 'El producto debe estar activo para ser creado.',
  'Code must be alphanumeric.': 'El código debe ser alfanumérico.',
  'Order not found.': 'Pedido no encontrado.',
  'Invalid status transition.': 'Transición de estado no permitida.',
  'Only admins can cancel orders.': 'Solo los administradores pueden cancelar pedidos.',
  'You can only cancel your own orders.': 'Solo podés cancelar tus propios pedidos.',
  'Order must have at least one product.': 'El pedido debe tener al menos un producto.',
  'One or more products not found.': 'Uno o más productos no encontrados.',
  'Product already has an active promotion.': 'El producto ya tiene una promoción activa.',
  'Promotion not found.': 'Promoción no encontrada.',
  'Delivery type name cannot be empty.': 'El nombre del tipo de envío no puede estar vacío.',
  'DateFrom must be less than DateTo.': 'La fecha desde debe ser menor que la fecha hasta.',
  'dateFrom must be before dateTo.': 'La fecha desde debe ser anterior a la fecha hasta.',
  'dateFrom and dateTo are required.': 'Las fechas son requeridas.',
  'Country code is not supported.': 'El código de país no es válido.',
  'date is required.': 'La fecha es requerida.',
};

export function translateError(message: string | undefined, fallback: string): string {
  if (!message) return fallback;
  if (errorMap[message]) return errorMap[message];
  if (message.includes('inactive')) return 'El producto está inactivo y no puede usarse para realizar pedidos.';
  if (message.includes('already exists')) return 'Ya existe un registro con ese código.';
  if (message.includes('not found')) return 'El registro no fue encontrado.';
  return fallback;
}
