import {
  AfterViewInit,
  Component,
  ElementRef,
  EventEmitter,
  Input,
  OnChanges,
  OnDestroy,
  Output,
  SimpleChanges,
  ViewChild
} from '@angular/core';

import * as L from 'leaflet';

import {
  GeoCoordinate
} from '../../../../api-services/transport-orders/transport-orders-api.model';

type LocationType = 'loading' | 'unloading';

@Component({
  selector: 'app-transport-route-map',
  standalone: false,
  templateUrl: './transport-route-map.component.html',
  styleUrl: './transport-route-map.component.scss'
})
export class TransportRouteMapComponent
  implements AfterViewInit, OnChanges, OnDestroy {

  @ViewChild('mapContainer', { static: true })
  private mapContainer!: ElementRef<HTMLDivElement>;

  @Input() loadingPoint: GeoCoordinate | null = null;

  @Input() unloadingPoint: GeoCoordinate | null = null;

  @Input() geometry: GeoCoordinate[] = [];

  @Input() readOnly = false;

  @Output() loadingPointChange =
    new EventEmitter<GeoCoordinate | null>();

  @Output() unloadingPointChange =
    new EventEmitter<GeoCoordinate | null>();

  private map?: L.Map;

  private loadingMarker?: L.Marker;

  private unloadingMarker?: L.Marker;

  private routeLine?: L.Polyline;

  private resizeObserver?: ResizeObserver;

  selectionMode: LocationType | null = null;

  tileError = false;

  private readonly initialCenter: L.LatLngTuple = [
    44.2,
    17.9
  ];

  ngAfterViewInit(): void {

    this.initializeMap();

    this.renderMap();

    this.fitMap();

    this.observeMapSize();
  }

  ngOnChanges(changes: SimpleChanges): void {

    if (this.readOnly) {
      this.selectionMode = null;
    }

    if (!this.map) {
      return;
    }

    this.renderMap();

    if (changes['geometry'] && this.geometry.length > 1) {
      this.fitMap();
    }
  }

  private initializeMap(): void {

    this.map = L.map(
      this.mapContainer.nativeElement,
      {
        center: this.initialCenter,
        zoom: 7,
        zoomControl: true,
        minZoom: 3,
        maxZoom: 19
      }
    );

    const tiles = L.tileLayer(
      'https://tile.openstreetmap.org/{z}/{x}/{y}.png',
      {
        maxZoom: 19,
        attribution:
          '&copy; <a href="https://www.openstreetmap.org/copyright">' +
          'OpenStreetMap</a> contributors'
      }
    );

    tiles.on('tileerror', () => {
      this.tileError = true;
    });

    tiles.on('loading', () => {
      this.tileError = false;
    });

    tiles.addTo(this.map);

    this.map.on('click', (event: L.LeafletMouseEvent) => {

      if (this.readOnly || !this.selectionMode) {
        return;
      }

      const point = this.normalizePoint(
        event.latlng
      );

      this.emitPoint(this.selectionMode, point);

      this.selectionMode = null;
    });
  }

  selectLocation(type: LocationType): void {

    if (this.readOnly) {
      return;
    }

    this.selectionMode = type;
  }

  cancelSelection(): void {

    this.selectionMode = null;
  }

  clearLocation(type: LocationType): void {

    if (this.readOnly) {
      return;
    }

    this.selectionMode = null;

    this.emitPoint(type, null);
  }

  private emitPoint(
    type: LocationType,
    point: GeoCoordinate | null
  ): void {

    if (type === 'loading') {
      this.loadingPointChange.emit(point);
    } else {
      this.unloadingPointChange.emit(point);
    }
  }

  private renderMap(): void {

    if (!this.map) {
      return;
    }

    this.loadingMarker?.remove();

    this.unloadingMarker?.remove();

    this.routeLine?.remove();

    this.loadingMarker = undefined;

    this.unloadingMarker = undefined;

    this.routeLine = undefined;

    if (this.loadingPoint) {

      this.loadingMarker = this.createMarker(
        this.loadingPoint,
        'loading'
      );
    }

    if (this.unloadingPoint) {

      this.unloadingMarker = this.createMarker(
        this.unloadingPoint,
        'unloading'
      );
    }

    if (this.geometry.length > 1) {

      const points: L.LatLngTuple[] =
        this.geometry.map(point => [
          point.latitude,
          point.longitude
        ]);

      this.routeLine = L.polyline(
        points,
        {
          color: '#2563eb',
          weight: 5,
          opacity: 0.9
        }
      ).addTo(this.map);
    }
  }

  private createMarker(
    point: GeoCoordinate,
    type: LocationType
  ): L.Marker {

    const isLoading = type === 'loading';

    const label = isLoading ? 'A' : 'B';

    const color = isLoading ? '#15803d' : '#b91c1c';

    const title = isLoading
      ? 'Mjesto utovara'
      : 'Mjesto istovara';

    const icon = L.divIcon({

      className: '',

      html: `
        <div style="
          width: 30px;
          height: 30px;
          background: ${color};
          color: white;
          border: 2px solid white;
          border-radius: 50%;
          display: flex;
          align-items: center;
          justify-content: center;
          font-weight: 700;
          box-shadow: 0 2px 6px rgba(0,0,0,0.3);
        ">
          ${label}
        </div>
      `,

      iconSize: [34, 34],

      iconAnchor: [17, 17]
    });

    const marker = L.marker(
      [point.latitude, point.longitude],
      {
        icon,
        title,
        draggable: !this.readOnly,
        keyboard: true,
        bubblingMouseEvents: false
      }
    );

    marker.bindTooltip(title);

    marker.on('dragend', () => {

      if (this.readOnly) {
        return;
      }

      const location = this.normalizePoint(
        marker.getLatLng()
      );

      this.emitPoint(type, location);
    });

    return marker.addTo(this.map!);
  }

  fitMap(): void {

    if (!this.map) {
      return;
    }

    const points: L.LatLngTuple[] = [];

    if (this.loadingPoint) {
      points.push([
        this.loadingPoint.latitude,
        this.loadingPoint.longitude
      ]);
    }

    if (this.unloadingPoint) {
      points.push([
        this.unloadingPoint.latitude,
        this.unloadingPoint.longitude
      ]);
    }

    for (const point of this.geometry) {
      points.push([
        point.latitude,
        point.longitude
      ]);
    }

    this.map.invalidateSize();

    if (points.length === 0) {

      this.map.setView(
        this.initialCenter,
        7
      );

      return;
    }

    if (points.length === 1) {

      this.map.setView(points[0], 12);

      return;
    }

    this.map.fitBounds(
      L.latLngBounds(points),
      {
        padding: [35, 35],
        maxZoom: 15
      }
    );
  }

  private normalizePoint(
    point: L.LatLng
  ): GeoCoordinate {

    const wrapped = point.wrap();

    const latitude = Math.max(
      -90,
      Math.min(90, wrapped.lat)
    );

    const round = (value: number): number =>
      Math.sign(value) *
      Math.round(Math.abs(value) * 1_000_000) /
      1_000_000;

    return {
      latitude: round(latitude),
      longitude: round(wrapped.lng)
    };
  }

  private observeMapSize(): void {

    this.resizeObserver = new ResizeObserver(() => {

      this.map?.invalidateSize({
        pan: false
      });
    });

    this.resizeObserver.observe(
      this.mapContainer.nativeElement
    );
  }

  ngOnDestroy(): void {

    this.resizeObserver?.disconnect();

    this.map?.off();

    this.map?.remove();

    this.map = undefined;
  }
}