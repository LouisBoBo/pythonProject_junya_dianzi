import React from "react";
import styles from "./index.less";
export default class Block extends React.Component {
  constructor(props) {
    super(props);
  }
  render() {
    return (
      <div className={styles.demoBlock}>
        <div className={styles.title}>{this.props.title}</div>
        <div
          className={styles.content}
        >
          {this.props.children}
        </div>
      </div>
    )
  }
};


