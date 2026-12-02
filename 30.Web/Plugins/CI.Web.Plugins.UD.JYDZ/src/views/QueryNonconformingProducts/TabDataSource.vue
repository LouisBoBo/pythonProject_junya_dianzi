<template>
   <div id="containerChart"></div>
  </template>
  
  <script>
 import '@antv/x6-vue-shape'
import { Graph, Shape, Addon, FunctionExt, DataUri } from '@antv/x6'
const data = {}
export default {
    data() {
      return {
        graph:'',
        connectEdgeType:{  //连线方式
          connector: 'normal',
          shape: 'custom-edge-label',
          router: {
            name: ''
          }
        },
        grid:{ // 网格设置
          size: 20,      // 网格大小 10px
          visible: true, // 渲染网格背景
          type: 'mesh',
          args: {
            color: '#D0D0D0',
            thickness: 1, // 网格线宽度/网格点大小
            factor: 10
          }
        }
      }
    },
    mounted () {
        this.initX6()
    },
    methods: {
        initX6(){
          var _that = this
          this.graph = new Graph({
            container: document.getElementById('containerChart'),
            width: 1700,
            height: '100%',
            grid: _that.grid,
            resizing: { // 调整节点宽高
              enabled: true,
              orthogonal:false,
            }, 
            selecting: true, // 可选
            snapline:  true,
            interacting: {
              edgeLabelMovable: true
            },
            connecting: { // 节点连接
              anchor: 'center',
              connectionPoint: 'anchor',
              allowBlank: false,
              snap: true,
              createEdge () {
                return new Shape.Edge({
                  attrs: {
                    line: {
                      stroke: '#1890ff',
                      strokeWidth: 1,
                      targetMarker: {
                        name: 'classic',
                        size: 8
                      },
                      strokeDasharray: 0, //虚线
                      style: {
                        animation: 'ant-line 30s infinite linear',
                      }
                    }
                  },
                  label: {
                    text:''
                  },
                  connector: _that.connectEdgeType.connector,
                  router: {
                    name: _that.connectEdgeType.router.name || ''
                  },
                  zIndex: 0
                })
              }
            },
            highlighting: {
              magnetAvailable: {
                name: 'stroke',
                args: {
                  padding: 4,
                  attrs: {
                    strokeWidth: 4,
                    stroke: '#6a6c8a'
                  }
                }
              }
            },
          });
          insertCss(`
            @keyframes ant-line {
              to {
                  stroke-dashoffset: -1000
              }
            }
          `)
          this.graph.fromJSON(data)
          this.graph.history.redo()
          this.graph.history.undo()
          this.graph.enablePanning()
          this.graph.enableMouseWheel()
          // 鼠标移入移出节点
          this.graph.on('node:mouseenter',FunctionExt.debounce(() => {
            const container =  document.getElementById('containerChart')
            const ports = container.querySelectorAll(
              '.x6-port-body'
            )
            this.showPorts(ports, true)
          }), 500)
          this.graph.on('node:mouseleave', () => {
            const container =  document.getElementById('containerChart')
            const ports = container.querySelectorAll(
              '.x6-port-body'
            )
            this.showPorts(ports, false)
          })
          this.graph.on('blank:click', () => {
            this.type = 'grid'
          })
          this.graph.on('cell:click', ({ cell }) => {
            this.type = cell.isNode() ? 'node' : 'edge'
          })
          this.graph.on('selection:changed', (args) => {
            args.added.forEach(cell => {
              this.selectCell = cell
              if(cell.isEdge()){
                cell.isEdge() && cell.attr('line/strokeDasharray', 5) //虚线蚂蚁线
                cell.addTools([
                  {
                    name: 'vertices',
                    args: {
                      padding: 4,
                      attrs: {
                        strokeWidth: 0.1,
                        stroke: '#2d8cf0',
                        fill: '#ffffff',
                      }
                    }
                  }
                ])
              }
            })
            args.removed.forEach(cell => {
              cell.isEdge() && cell.attr('line/strokeDasharray', 0)  //正常线
              cell.removeTools()
            })
          })
      }
    }
}
