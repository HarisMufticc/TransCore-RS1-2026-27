import { TransportOrderStatus as Status } from '../../api-services/transport-orders/transport-orders-api.model';

export const driverStatuses = [
  { value: Status.Assigned, label: 'Dodijeljen' },
  { value: Status.InProgress, label: 'U toku' },
  { value: Status.Completed, label: 'Izvršen' },
  { value: Status.Closed, label: 'Zatvoren' },
  { value: Status.Cancelled, label: 'Otkazan' }
];

export function statusLabel(status: Status): string {
  return driverStatuses.find(item => item.value === status)?.label ?? 'Nepoznat status';
}

const formatter = new Intl.DateTimeFormat('bs-BA', {
  timeZone: 'Europe/Sarajevo', day: '2-digit', month: '2-digit', year: 'numeric',
  hour: '2-digit', minute: '2-digit', hourCycle: 'h23'
});

export function localTime(value: string | null): string {
  if (!value) return '—';
  const utc = /Z$|[+-]\d\d:\d\d$/i.test(value) ? value : value + 'Z';
  return formatter.format(new Date(utc));
}
