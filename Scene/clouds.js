// Sky-only regions mapped to the 736 × 417 anime still. They stop short of
// the characters, including fingers, hair tips, and Naruto's headband tails.
const cloudRegions = [
  [[209, 1], [730, 1], [730, 94], [648, 88], [554, 81], [473, 102], [413, 72], [343, 68], [312, 128], [266, 171], [218, 139]],
  [[10, 111], [93, 95], [93, 123], [69, 176], [42, 217], [49, 284], [9, 327]],
  [[452, 105], [548, 98], [551, 142], [532, 199], [504, 230], [479, 224], [493, 201], [476, 160]],
  [[205, 287], [243, 280], [267, 263], [293, 269], [281, 361], [225, 392], [208, 373]]
];

function distanceInside(x, y, points) {
  let inside = false;
  let distance = Infinity;
  for (let i = 0, j = points.length - 1; i < points.length; j = i++) {
    const [ax, ay] = points[j];
    const [bx, by] = points[i];
    if ((ay > y) !== (by > y) && x < ax + (bx - ax) * (y - ay) / (by - ay)) inside = !inside;
    const dx = bx - ax, dy = by - ay;
    const fraction = Math.min(1, Math.max(0, ((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy)));
    distance = Math.min(distance, (x - ax - fraction * dx) ** 2 + (y - ay - fraction * dy) ** 2);
  }
  return inside ? Math.sqrt(distance) : 0;
}

class CloudsOnly {
  constructor(canvas, context, image) {
    this.context = context;
    this.image = image;
    this.layer = document.createElement("canvas");
    this.layer.className = "cloud-layer";
    canvas.after(this.layer);
    this.overlay = this.layer.getContext("2d");

    this.cloud = document.createElement("canvas");
    this.cloud.width = image.width;
    this.cloud.height = image.height;
    this.cloudContext = this.cloud.getContext("2d", { willReadFrequently: true });
    this.cloudContext.drawImage(image, 0, 0);
    this.source = this.cloudContext.getImageData(0, 0, image.width, image.height).data;
    this.frame = this.cloudContext.createImageData(image.width, image.height);
    this.feather = new Float32Array(image.width * image.height);
    this.active = [];
    for (let y = 0; y < image.height; y++) {
      for (let x = 0; x < image.width; x++) {
        const distance = Math.max(...cloudRegions.map(region => distanceInside(x, y, region)));
        if (distance <= 1) continue;
        const p = y * image.width + x;
        const [r, g, b] = this.source.subarray(4 * p, 4 * p + 3);
        // Keep white star points and dark sky outside the moving cloud texture.
        const color = Math.min(1, Math.max(0, (g - r - 12) / 32), Math.max(0, (g - Math.max(r, b) - 6) / 18));
        const edge = Math.min(1, (distance - 1) / 18);
        const opacity = edge * edge * (3 - 2 * edge) * color;
        if (opacity <= 0) continue;
        this.feather[p] = opacity;
        this.active.push(p);
      }
    }
  }

  resize(width, height) {
    const scale = window.devicePixelRatio || 1;
    this.layer.width = Math.max(1, Math.round(width * scale));
    this.layer.height = Math.max(1, Math.round(height * scale));
    this.overlay.setTransform(scale, 0, 0, scale, 0, 0);
    this.overlay.imageSmoothingQuality = "high";
    const fit = Math.min(width / this.image.width, height / this.image.height);
    const w = this.image.width * fit, h = this.image.height * fit;
    this.rect = [(width - w) / 2, (height - h) / 2, w, h];
    this.width = width;
    this.height = height;
    this.context.imageSmoothingEnabled = true;
    this.context.imageSmoothingQuality = "high";
    this.context.fillStyle = "#080c16";
    this.context.fillRect(0, 0, width, height);
    this.context.drawImage(this.image, ...this.rect);
  }

  paint(now) {
    const w = this.image.width;
    const phase = 2 * Math.PI * ((now % 14000) / 14000);
    const dest = this.frame.data;
    const source = this.source;
    for (const p of this.active) {
      const x = p % w, y = Math.floor(p / w);
      const amplitude = this.feather[p];
      const sx = x + 15 * amplitude * Math.sin(phase + y / 110);
      const sy = y + 4 * amplitude * Math.cos(phase + x / 210);
      const ix = Math.floor(sx), iy = Math.floor(sy);
      const a = iy * w + ix;
      const dst = 4 * p;
      // Limit sampling to masked sky, even at the widest part of the drift.
      if (ix < 0 || ix + 1 >= w || iy < 0 || iy + 1 >= this.image.height ||
          Math.min(this.feather[a], this.feather[a+1], this.feather[a+w], this.feather[a+w+1]) === 0) {
        dest[dst + 3] = 0;
        continue;
      }
      const fx = sx - ix, fy = sy - iy;
      for (let channel = 0; channel < 3; channel++) {
        const i = 4 * a + channel;
        dest[dst + channel] =
          (source[i] * (1 - fx) + source[i + 4] * fx) * (1 - fy) +
          (source[i + 4 * w] * (1 - fx) + source[i + 4 * w + 4] * fx) * fy;
      }
      dest[dst + 3] = Math.round(255 * amplitude);
    }
    this.cloudContext.putImageData(this.frame, 0, 0);
    this.overlay.clearRect(0, 0, this.width, this.height);
    this.overlay.drawImage(this.cloud, ...this.rect);
  }
}
