module dut(output logic [1:0] state);
  initial begin
    state = 0;
    #5 state = 1;
    #5 state = 2;
  end
endmodule

module tb;
  logic [1:0] state;
  dut u(state);
  initial begin
    #1; if(state!==0) $fatal(1, "t=1 state should be 0");
    #5; if(state!==1) $fatal(1, "t=6 state should be 1");
    #5; if(state!==2) $fatal(1, "t=11 state should be 2");
    $display("SVSPRINT_PASS timeline");
    $finish;
  end
endmodule
