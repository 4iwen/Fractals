#!/bin/bash
docker run -it \
  -v "$PWD/..:/mnt" \
  -v "$PWD/.bashrc:/root/.bashrc" \
  -w "/mnt" \
  --env-file "env" \
  --env-file "secrets" \
  registry.gl.iga.ksi.fit.cvut.cz/tools/gallery:latest \
  bash
